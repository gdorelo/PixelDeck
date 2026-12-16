using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace PixelDeckSaver {
    public sealed class WeatherCity {
        public string Id, Name, Country, Region, Timezone;
        public double Latitude, Longitude;
        public override string ToString() { return Name + " / " + Region + " / " + Country; }
        internal string Label { get { return Cities.PixelText(Name); } }
    }
    public sealed class CityCatalog { public int Version=1; public string Selected="cordoba"; public List<WeatherCity> Cities=new List<WeatherCity>(); }
    internal static class Cities {
        static string FilePath { get { return Path.Combine(Program.Home,"Cities.json"); } }
        internal static string PixelText(string value) {
            var result=new StringBuilder();foreach(char c in (value??"").Normalize(NormalizationForm.FormD))
                if(CharUnicodeInfo.GetUnicodeCategory(c)!=UnicodeCategory.NonSpacingMark && c>=32 && c<127 && c!='|')result.Append(c);
            return result.ToString().ToUpperInvariant();
        }
        static WeatherCity City(string id,string name,string country,string region,double lat,double lon,string timezone) {
            return new WeatherCity{Id=id,Name=name,Country=country,Region=region,Latitude=lat,Longitude=lon,Timezone=timezone};
        }
        internal static CityCatalog Load() {
            if(File.Exists(FilePath)) {
                var existing=Program.Json.Deserialize<CityCatalog>(File.ReadAllText(FilePath));
                if(existing==null || existing.Cities==null || existing.Cities.Count==0)throw new InvalidDataException("Saved weather cities are missing.");
                foreach(var city in existing.Cities)Validate(city);
                if(!existing.Cities.Any(c=>c.Id==existing.Selected))existing.Selected=existing.Cities[0].Id;
                return existing;
            }
            var catalog=new CityCatalog{Selected="london"};catalog.Cities.Add(City("london","London","GB","England",51.50853,-0.12574,"Europe/London"));Save(catalog);return catalog;
        }
        static void Validate(WeatherCity city) {
            if(city==null || city.Id==null || !Regex.IsMatch(city.Id,@"^[a-z0-9-]{1,50}$") || string.IsNullOrWhiteSpace(city.Name) || string.IsNullOrWhiteSpace(city.Timezone) || city.Latitude < -90 || city.Latitude > 90 || city.Longitude < -180 || city.Longitude > 180)throw new InvalidDataException("A saved weather city is invalid.");
        }
        internal static void Save(CityCatalog catalog) { foreach(var city in catalog.Cities)Validate(city);Atomic(FilePath,Program.Json.Serialize(catalog)); }
        internal static void Atomic(string path,string text) {
            using(var mutex=new Mutex(false,"Local\\PixelDeck-WeatherFile-"+Path.GetFileName(path))){
                bool acquired=false;try{try{acquired=mutex.WaitOne(5000);}catch(AbandonedMutexException){acquired=true;}if(!acquired)throw new IOException("Weather cache is busy.");
                    Directory.CreateDirectory(Path.GetDirectoryName(path));string temporary=path+"."+Guid.NewGuid().ToString("N")+".tmp";
                    try{File.WriteAllText(temporary,text,new UTF8Encoding(false));for(int attempt=0;;attempt++){try{if(File.Exists(path))File.Replace(temporary,path,null);else File.Move(temporary,path);break;}catch(IOException){if(attempt>=4)throw;Thread.Sleep(20);}}}finally{if(File.Exists(temporary))File.Delete(temporary);}
                }finally{if(acquired)mutex.ReleaseMutex();}
            }
        }
        internal static WeatherCity Current() {var catalog=Load();return catalog.Cities.First(c=>c.Id==catalog.Selected);}
        internal static void Select(string direction) {
            using(var mutex=new Mutex(false,"Local\\PixelDeck-WeatherCities")){mutex.WaitOne();try{
                var catalog=Load();int index=catalog.Cities.FindIndex(c=>c.Id==catalog.Selected);
                if(direction=="next" || direction=="prev")index=(index+(direction=="next"?1:catalog.Cities.Count-1))%catalog.Cities.Count;
                else {index=catalog.Cities.FindIndex(c=>c.Id==direction);if(index<0)throw new ArgumentException("That city is not saved.");}
                catalog.Selected=catalog.Cities[index].Id;Save(catalog);
            }finally{mutex.ReleaseMutex();}}Themes.Notify();
        }
        internal static void Add(WeatherCity city) {
            Validate(city);using(var mutex=new Mutex(false,"Local\\PixelDeck-WeatherCities")){mutex.WaitOne();try{var catalog=Load();if(!catalog.Cities.Any(c=>c.Id==city.Id)){catalog.Cities.Add(city);Save(catalog);}}finally{mutex.ReleaseMutex();}}
        }
        internal static void Remove(string id) {
            using(var mutex=new Mutex(false,"Local\\PixelDeck-WeatherCities")){mutex.WaitOne();try{var catalog=Load();if(catalog.Cities.Count==1)throw new InvalidOperationException("Keep at least one city.");catalog.Cities.RemoveAll(c=>c.Id==id);
                if(catalog.Selected==id)catalog.Selected=catalog.Cities[0].Id;Save(catalog);
            }finally{mutex.ReleaseMutex();}}Themes.Notify();
        }
        internal static WeatherCity[] Search(string query) {
            query=(query??"").Trim();if(query.Length<2)return new WeatherCity[0];
            string country=null;int comma=query.LastIndexOf(',');
            if(comma>0){country=CountryCode(query.Substring(comma+1).Trim());if(country!=null)query=query.Substring(0,comma).Trim();}
            string url="https://geocoding-api.open-meteo.com/v1/search?name="+Uri.EscapeDataString(query)+"&count=12&language=en";
            // Use the explicit country filter: deployed geocoding servers may not yet
            // support the newer comma-qualified name syntax.
            if(country!=null)url+="&countryCode="+country;
            var reply=Program.Json.Deserialize<GeocodeReply>(Download(url));
            return reply==null || reply.results==null?new WeatherCity[0]:reply.results.Where(r=>r.feature_code!=null && r.feature_code.StartsWith("P") && !string.IsNullOrWhiteSpace(r.timezone)).Select(r=>City("geo-"+r.id,r.name,r.country_code,string.IsNullOrWhiteSpace(r.admin2)?r.admin1:r.admin2,r.latitude,r.longitude,r.timezone)).ToArray();
        }
        static string CountryCode(string qualifier) {
            foreach(var culture in CultureInfo.GetCultures(CultureTypes.SpecificCultures)){
                var region=new RegionInfo(culture.Name);
                if(string.Equals(qualifier,region.TwoLetterISORegionName,StringComparison.OrdinalIgnoreCase) || string.Equals(qualifier,region.EnglishName,StringComparison.OrdinalIgnoreCase) || string.Equals(qualifier,region.NativeName,StringComparison.OrdinalIgnoreCase) || string.Equals(qualifier,region.DisplayName,StringComparison.OrdinalIgnoreCase))return region.TwoLetterISORegionName;
            }
            return null;
        }
        internal static string Download(string url) {
            ServicePointManager.SecurityProtocol|=SecurityProtocolType.Tls12;
            var request=(HttpWebRequest)WebRequest.Create(url);request.UserAgent="PixelDeck/1.0 personal weather";request.Timeout=15000;request.ReadWriteTimeout=15000;
            using(var response=request.GetResponse())using(var reader=new StreamReader(response.GetResponseStream()))return reader.ReadToEnd();
        }
        public sealed class GeocodeReply { public GeocodeResult[] results {get;set;} }
        public sealed class GeocodeResult {
            public long id {get;set;} public string name {get;set;} public string country_code {get;set;} public string admin1 {get;set;} public string admin2 {get;set;} public string timezone {get;set;} public string feature_code {get;set;}
            public double latitude {get;set;} public double longitude {get;set;}
        }
    }
}
