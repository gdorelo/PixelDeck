using System;
using System.Linq;
using System.Threading;
using System.Windows.Automation;

namespace PixelDeck {
internal static partial class Program {
    static AutomationElement DiscordVoiceButton(IntPtr window,string action) {
        var root=AutomationElement.FromHandle(window);
        var panel=root.FindFirst(TreeScope.Descendants,new PropertyCondition(AutomationElement.NameProperty,"User status and settings"))??root;
        string first=action=="mute"?"Mute":"Deafen",second=action=="mute"?"Unmute":"Undeafen";
        var candidates=panel.FindAll(TreeScope.Descendants,new AndCondition(
            new OrCondition(new PropertyCondition(AutomationElement.ControlTypeProperty,ControlType.Button),new PropertyCondition(AutomationElement.ControlTypeProperty,ControlType.CheckBox)),
            new OrCondition(new PropertyCondition(AutomationElement.NameProperty,first),new PropertyCondition(AutomationElement.NameProperty,second))));
        if(candidates.Count!=1) throw new InvalidOperationException("Open Discord's main window and close its Settings screen, then retry.");
        var button=candidates[0];
        if(!button.Current.IsEnabled) throw new InvalidOperationException("Discord's voice control is currently unavailable.");
        return button;
    }
    static bool? DiscordVoiceState(AutomationElement button) {
        object pattern;
        if(button.TryGetCurrentPattern(TogglePattern.Pattern,out pattern)) {
            var state=((TogglePattern)pattern).Current.ToggleState;
            if(state!=ToggleState.Indeterminate) return state==ToggleState.On;
        }
        if(button.Current.Name=="Unmute" || button.Current.Name=="Undeafen") return true;
        return null;
    }
    static void DiscordVoiceControl(IntPtr window,string action) {
        if(action=="status") {
            foreach(var kind in new[]{"mute","deafen"}) {
                var button=DiscordVoiceButton(window,kind);var state=DiscordVoiceState(button);
                Say("discord-control",kind,state.HasValue?(state.Value?"on":"off"):"unknown",string.Join(",",button.GetSupportedPatterns().Select(x=>x.ProgrammaticName).ToArray()));
            }
            return;
        }
        var target=DiscordVoiceButton(window,action);var before=DiscordVoiceState(target);object control;
        if(target.TryGetCurrentPattern(TogglePattern.Pattern,out control)) ((TogglePattern)control).Toggle();
        else if(target.TryGetCurrentPattern(InvokePattern.Pattern,out control)) ((InvokePattern)control).Invoke();
        else throw new InvalidOperationException("Discord does not currently expose an accessible voice button. Open Discord and retry.");
        bool? after=null;
        for(int i=0;i<10;i++) {
            Thread.Sleep(50);after=DiscordVoiceState(DiscordVoiceButton(window,action));
            if(!before.HasValue || (after.HasValue && before.Value!=after.Value)) break;
        }
        if(before.HasValue && (!after.HasValue || before.Value==after.Value)) throw new InvalidOperationException("Discord did not confirm the voice control change. Check its state before retrying.");
        Say("OK",action=="mute"?(after.HasValue?(after.Value?"Discord microphone muted":"Discord microphone unmuted"):"Discord microphone button activated"):(after.HasValue?(after.Value?"Discord audio deafened":"Discord audio undeafened"):"Discord deafen button activated"));
    }
}
}
