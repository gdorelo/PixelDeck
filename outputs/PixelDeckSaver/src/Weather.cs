using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using System.Threading;
using System.Text;

namespace PixelDeckSaver {
    public sealed class DayWeather { public DateTime Date; public int Code; public double High, Low; public int? Rain; }
    public sealed class WeatherData {
        public DateTime UpdatedUtc;
        public DateTime Observation;
        public double Temperature, FeelsLike;
        public int Code;
        public bool Daytime;
        public int UtcOffsetSeconds;
        public string CityId, CityName="CORDOBA", Country="AR";
        public DayWeather[] Days = new DayWeather[0];
    }
    internal sealed class WeatherStore {
        internal WeatherData Data = new WeatherData();
        internal event Action Changed;
        DateTime next = DateTime.MinValue;
        volatile bool loading;
        WeatherCity city;
        internal static string DisplayFile {get{return Path.Combine(Program.Home,"WeatherDisplay.txt");}}
        static string Cache(WeatherCity city) {return city.Id=="cordoba"?Path.Combine(Program.Home,"Weather.json"):Path.Combine(Program.Home,"WeatherCache",city.Id+".json");}
        internal WeatherStore() {
            SelectCurrentCity();
        }
        internal void SelectCurrentCity(bool reload=false) {
            WeatherCity selected=Cities.Current();if(!reload && city!=null && selected.Id==city.Id)return;
            city=selected;Data=LoadCache(city);next=Fresh(Data)?Data.UpdatedUtc.AddMinutes(20):DateTime.MinValue;
            Publish(city,Data);
        }
        static void Attach(WeatherData data,WeatherCity city){data.CityId=city.Id;data.CityName=city.Label;data.Country=city.Country;}
        static WeatherData LoadCache(WeatherCity city) {
            var data=new WeatherData();try{string cache=Cache(city);if(File.Exists(cache))data=Parse(File.ReadAllText(cache),File.GetLastWriteTimeUtc(cache));}catch{}
            Attach(data,city);return data;
        }
        static bool Fresh(WeatherData data) {return data.UpdatedUtc>DateTime.UtcNow.AddMinutes(-20) && data.Days.Length==7 && data.Days[0].Date==DateTime.UtcNow.AddSeconds(data.UtcOffsetSeconds).Date;}
        internal void Tick() {
            if (loading || DateTime.UtcNow < next) return;
            loading = true;
            WeatherCity requested=city;
            Task.Run(() => {
                bool ok = RefreshCity(requested);
                next = requested.Id==city.Id?DateTime.UtcNow.AddMinutes(ok ? 20 : 5):DateTime.MinValue;
                loading = false;
                Action changed=Changed;if(changed!=null)changed();
            });
        }
        internal bool RefreshBlocking() {
            return RefreshCity(city);
        }
        internal bool Warm(WeatherCity requested) {return RefreshCity(requested);}
        bool RefreshCity(WeatherCity requested) {
            try {
                using(var mutex=new Mutex(false,"Local\\PixelDeck-Weather-"+requested.Id)){
                    bool acquired=false;try{try{acquired=mutex.WaitOne(20000);}catch(AbandonedMutexException){acquired=true;}if(!acquired)return false;
                        WeatherData current=LoadCache(requested);
                        if(!Fresh(current)){
                            string url="https://api.open-meteo.com/v1/forecast?latitude="+requested.Latitude.ToString(CultureInfo.InvariantCulture)+"&longitude="+requested.Longitude.ToString(CultureInfo.InvariantCulture)+"&current=temperature_2m,apparent_temperature,is_day,weather_code&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max&timezone="+Uri.EscapeDataString(requested.Timezone)+"&forecast_days=7";
                            string json=Cities.Download(url);current=Parse(json,DateTime.UtcNow);Attach(current,requested);Cities.Atomic(Cache(requested),json);
                        }
                        if(city.Id==requested.Id){Data=current;Publish(requested,current);}
                    }finally{if(acquired)mutex.ReleaseMutex();}
                }
                return true;
            } catch { return false; }
        }
        internal static WeatherData Parse(string json, DateTime updated) {
            var root = Program.Json.Deserialize<Reply>(json);
            if (root == null || root.current == null || root.daily == null || root.daily.time == null || root.daily.time.Length < 7) throw new InvalidDataException("Seven forecast days are required.");
            var data = new WeatherData { UpdatedUtc = updated, Temperature = root.current.temperature_2m, FeelsLike = root.current.apparent_temperature,
                Code = root.current.weather_code, Daytime = root.current.is_day == 1, UtcOffsetSeconds=root.utc_offset_seconds,Observation = DateTime.Parse(root.current.time, CultureInfo.InvariantCulture), Days = new DayWeather[7] };
            for (int i = 0; i < 7; i++) data.Days[i] = new DayWeather { Date = DateTime.ParseExact(root.daily.time[i], "yyyy-MM-dd", CultureInfo.InvariantCulture),
                Code = root.daily.weather_code[i], High = root.daily.temperature_2m_max[i], Low = root.daily.temperature_2m_min[i], Rain = root.daily.precipitation_probability_max[i] };
            return data;
        }
        public sealed class Reply { public Current current { get; set; } public Daily daily { get; set; } public int utc_offset_seconds {get;set;} }
        public sealed class Current { public string time { get; set; } public double temperature_2m { get; set; } public double apparent_temperature { get; set; } public int weather_code { get; set; } public int is_day { get; set; } }
        public sealed class Daily { public string[] time { get; set; } public int[] weather_code { get; set; } public double[] temperature_2m_max { get; set; } public double[] temperature_2m_min { get; set; } public int?[] precipitation_probability_max { get; set; } }
        internal static void Publish(WeatherCity city,WeatherData data) {
            if(Cities.Current().Id==city.Id)Cities.Atomic(DisplayFile,Packet(city,data));
        }
        internal static string Packet(WeatherCity city,WeatherData data) {
            var text=new StringBuilder();text.AppendLine("city|"+city.Id+"|"+city.Label+"|"+city.Country+"|"+city.Timezone);
            if(data.UpdatedUtc==DateTime.MinValue){text.AppendLine("state|loading");return text.ToString();}
            text.AppendLine("current|"+Math.Round(data.Temperature)+"|"+Math.Round(data.FeelsLike)+"|"+data.Code+"|"+(data.Daytime?"d":"n")+"|"+Condition(data.Code)+"|"+data.UpdatedUtc.ToLocalTime().ToString("HH:mm")+"|"+((DateTime.UtcNow-data.UpdatedUtc).TotalMinutes>=60?"SAVED":"UPDATED"));
            DateTime today=DateTime.UtcNow.AddSeconds(data.UtcOffsetSeconds).Date;
            for(int i=0;i<data.Days.Length;i++){DayWeather day=data.Days[i];string label=day.Date==today?"TODAY":day.Date.ToString("ddd d",CultureInfo.GetCultureInfo("en-US")).ToUpperInvariant();
                string full=Condition(day.Code),compact=full=="PARTLY CLOUDY"?"P.CLOUDY":full=="THUNDERSTORMS"?"STORMS":full;
                text.AppendLine("day|"+(i+1)+"|"+label+"|"+day.Code+"|"+Math.Round(day.High)+"|"+Math.Round(day.Low)+"|"+compact+"|"+(day.Rain.HasValue?day.Rain.Value.ToString():"--")+"|"+full);}
            return text.ToString();
        }
        internal static string Condition(int code) {
            if (code == 0) return "CLEAR";
            if (code <= 2) return "PARTLY CLOUDY";
            if (code == 3) return "CLOUDY";
            if (code == 45 || code == 48) return "FOG";
            if (code >= 95) return "THUNDERSTORMS";
            if (code >= 71 && code <= 77 || code == 85 || code == 86) return "SNOW";
            if (code >= 80 && code <= 82) return "SHOWERS";
            if (code >= 51 && code <= 57) return "DRIZZLE";
            return "RAIN";
        }
    }
}
