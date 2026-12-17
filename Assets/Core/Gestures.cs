using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using Phase=UnityEngine.InputSystem.TouchPhase;
using static UnityEngine.Mathf;

namespace WorldTree
{
    public sealed partial class Journey
    {
        int? moveId,lookId,buttonId,pinchId;
        Vector2 eye,second,down;
        float span;
        bool mapMoving,simulated;
        Keyboard Keys {
            get {
#if UNITY_EDITOR || UNITY_STANDALONE_OSX
                if(simulated)return proofKeys;
#endif
                return Keyboard.current;
            }
        }
        Touchscreen Touch {
            get {
#if UNITY_EDITOR || UNITY_STANDALONE_OSX
                if(simulated)return automation;
#endif
                return Touchscreen.current;
            }
        }
        void ResetContacts()
        {
            buttonId=moveId=lookId=pinchId=null;
            stick=Vector2.zero;active="";mapMoving=false;
            if(ui!=null){ui.Pressed=ui.Over="";}
        }
        void ReadInput()
        {
            if(page==Page.Tutor||page==Page.Inquiry) EditQuestion();
            else if(LookingUp) TypeInIndex();
            var keys=Keys;
            if(keys!=null)
            {
                if(keys.escapeKey.wasPressedThisFrame) {ActionFor("back");return;}
                if(OnWind)
                {
                    if(keys.leftArrowKey.wasPressedThisFrame||keys.aKey.wasPressedThisFrame)ActionFor("windL");
                    if(keys.upArrowKey.wasPressedThisFrame||keys.sKey.wasPressedThisFrame||keys.wKey.wasPressedThisFrame)ActionFor("windC");
                    if(keys.rightArrowKey.wasPressedThisFrame||keys.dKey.wasPressedThisFrame)ActionFor("windR");
                }
                if(page==Page.Field)
                {
                    if(keys.mKey.wasPressedThisFrame){OpenMap();return;}
                    if(keys.hKey.wasPressedThisFrame){ActionFor("hide");return;}
                    if(keys.spaceKey.wasPressedThisFrame && near!=""){ActionFor(near);return;}
                }
                if(page==Page.Map && keys.mKey.wasPressedThisFrame){CloseMap();return;}
            }
            if(Touch!=null)
            {
                foreach(TouchControl t in Touch.touches)
                {
                    var phase=t.phase.ReadValue();
                    if(phase==Phase.None||phase==Phase.Stationary)continue;
                    Contact(t.touchId.ReadValue(),ui.ScreenPt(t.position.ReadValue()),phase);
                }
            }
            if(simulated)return;
            var mouse=Mouse.current;
            if(mouse==null) return;
            var pos=ui.ScreenPt(mouse.position.ReadValue());
            if(mouse.leftButton.wasPressedThisFrame||mouse.rightButton.wasPressedThisFrame) Contact(-1,pos,Phase.Began);
            if(mouse.leftButton.isPressed||mouse.rightButton.isPressed) Contact(-1,pos,Phase.Moved);
            if(mouse.leftButton.wasReleasedThisFrame||mouse.rightButton.wasReleasedThisFrame)Contact(-1,pos,Phase.Ended);
            var target=ui.Hit(pos);
            if(ui.Over!=target){ui.Over=target;dirty=true;}
            var delta=mouse.scroll.y.ReadValue();
            if(Abs(delta)>.001f && target=="")Zoom(Clamp(delta,-1,1)*.52f);
        }
        void Zoom(float step)
        {
            if(page==Page.Map){mapRange=Clamp(mapRange-step,6.5f,14);dirty=true;}
            if(page==Page.Field){millVista=false;range=Clamp(range-step,2.4f,8);quarter=false;}
        }
        void Contact(int id,Vector2 pos,Phase phase)
        {
            if(phase==Phase.Began)
            {
                // A touch can report Began on several input updates. It still owns just one role.
                if (id==buttonId || id==lookId || id==moveId || id==pinchId) return;
                string key=ui.Hit(pos);
                if(key!="" && buttonId==null)
                {
                    buttonId=id;active=ui.Pressed=key;down=pos;dirty=true;return;
                }
                if(key!="" || (page!=Page.Field && page!=Page.Map))return;
                if(page==Page.Field && pos.x<ui.W*.44f && pos.y>ui.H*.35f && moveId==null && (id!=-1 || pos.x<255))
                {moveId=id;stickAt=pos;stick=Vector2.zero;}
                else if(lookId==null){lookId=id;eye=pos;starTap=stars&&OnChart(pos);starDown=pos;}
                else if(pinchId==null){starTap=false;pinchId=id;second=pos;span=Vector2.Distance(eye,pos);}
                return;
            }
            if (phase==Phase.Canceled||phase==Phase.Ended)
            {
                if(id==moveId){moveId=null;stick=Vector2.zero;}
                if(id==lookId)
                {
                    if(phase==Phase.Ended&&starTap&&stars&&Vector2.Distance(starDown,pos)<12)PickStar(pos);
                    starTap=false;lookId=pinchId=null;mapMoving=false;
                }
                if(id==pinchId)pinchId=null;
                if(id==buttonId)
                {
                    string action=active;
                    buttonId=null;active=ui.Pressed="";dirty=true;
                    if(phase!=Phase.Canceled && Vector2.Distance(down,pos)<35 && ui.Hit(pos)==action && Time.unscaledTime>=nextButton)
                    {nextButton=Time.unscaledTime+.09f;ActionFor(action);}
                }
                return;
            }
            if(id==moveId)
            {
                Vector2 v=(pos-stickAt)/58;v.y=-v.y;
                stick=v.magnitude<.09f?Vector2.zero:Vector2.ClampMagnitude(v,1);
            }
            if(pinchId!=null && (id==pinchId||id==lookId))
            {
                if(id==lookId)eye=pos;else second=pos;
                float d=Vector2.Distance(eye,second);
                Zoom((d-span)*.017f);span=d;return;
            }
            if(id==lookId)
            {
                if(starTap&&stars)
                {
                    if(Vector2.Distance(starDown,pos)<12)return;
                    starTap=false;
                }
                var delta=pos-eye;eye=pos;
                if(page==Page.Field) { if(delta.sqrMagnitude>.001f)millVista=false; yaw+=delta.x*.235f;pitch=Clamp(pitch+delta.y*.17f,-19,54); }
                if(page==Page.Map)
                {
                    mapYaw+=delta.x*.26f;mapPitch=Clamp(mapPitch+delta.y*.16f,-26,55);mapMoving=true;dirty=true;
                }
            }
        }
    }
}
