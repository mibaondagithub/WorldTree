using UnityEngine;
using static UnityEngine.Mathf;

namespace WorldTree
{
    public sealed partial class Journey
    {
        // Keep all screen changes on the tap release path. No score or traversal
        // updates are allowed while drawing, hovering, resizing or reading the map.
        void DeskAction(string key)
        {
            if(IndexAction(key)||StoryAction(key))return;
            if(key.StartsWith("rdGroup"))
            {
                int g=int.Parse(key.Substring(7));
                chosen=Canopy.At(Canopy.Bounds[g],Elevation);
                Sheet(Desk.Routes);return;
            }
            if(key.StartsWith("rdField"))
            {
                chosen=Canopy.At(int.Parse(key.Substring(7)),Elevation);
                return;
            }
            if(key.StartsWith("rdHeight"))
            {
                chosen=Canopy.At(Area,int.Parse(key.Substring(8)));
                return;
            }
            if(key.StartsWith("rdask")){StartLeaf(int.Parse(key.Substring(5)),false);return;}
            if(key.StartsWith("rdpick")){SubmitLeaf(int.Parse(key.Substring(6)));return;}
            if(key.StartsWith("rdshow")&&desk==Desk.Trial)
            {
                int k=int.Parse(key.Substring(6));
                selectedQuestion=schedule[k];picked=responses[k];firstLight=false;finalReport=true;
                Sheet(Desk.Feedback);return;
            }
            switch(key)
            {
                case "back":
                    switch(desk)
                    {
                        case Desk.Routes:ShelfClose();break;
                        case Desk.Travel:Sheet(afterSheet);break;
                        case Desk.Save:Sheet(Desk.History);break;
                        case Desk.Premise:Sheet(Desk.Duel);break;
                        case Desk.Source:ReadTopic();break;
                        case Desk.Duel:case Desk.Feedback:
                            if(finalReport)Sheet(Desk.Trial);
                            else ReadTopic();
                            break;
                        case Desk.Trial:ReadTopic();break;
                        default:ResetSheet();Sheet(Desk.Routes);break;
                    }
                    break;
                case "rddrop":
                    if(desk==Desk.Departure&&selectingStart){selectingStart=false;SetPage(Page.Title);}
                    break;
                case "rdterms": if(desk==Desk.Duel)Sheet(Desk.Premise);break;
                case "rdreturn": if(desk==Desk.Premise)Sheet(Desk.Duel);break;
                case "rdspirit": InviteSpirit();break;
                case "rdroutes": ResetSheet();Sheet(Desk.Routes);break;
                case "rdread": ReadTopic();break;
                case "rdneighbor": chosen=canopy.Bridge(chosen);ReadTopic();break;
                case "rdsource": Sheet(Desk.Source);break;
                case "rdcopy":
                    if(desk==Desk.Source)
                    {
                        GUIUtility.systemCopyBuffer=Course.reading.url;
                        Say("URLをコピーしました");
                    }
                    break;
                case "rdfrontier": chosen=Area*8+7;ReadTopic();break;
                case "rdhistory": Sheet(Desk.History);break;
                case "rdguide": Sheet(Desk.Guide);break;
                case "rdaward": Shed();break;
                case "rdsave": Sheet(Desk.Save);break;
                case "rdconfirm": if(desk==Desk.Save)SaveBranch();break;
                case "windRetry": if(windExam&&desk==Desk.Trial)EnterWind(0);break;
                case "rdexam": BeginPaired();break;
                case "rdreport": Sheet(Desk.Trial);break;
                case "rdaid": if(!Paired){aid=true;logbook.Guide(selectedQuestion);}break;
                case "rdwork": showWork=!showWork;break;
                case "rdredo": chosen=CurrentLeaf;StartLeaf(selectedQuestion%3,false);break;
                case "rdnext":
                    if(logbook.Score(chosen)<3)StartLeaf(FirstUnsolved(),false);
                    else if(Elevation<7){chosen++;ReadTopic();}
                    else {chosen=canopy.Bridge(chosen);ReadTopic();}
                    break;
                case "rdeasier":
                    if(Elevation>0)chosen--;
                    ReadTopic();break;
                case "rdexit":
                    if(climbing)Land(standing,false);
                    else if(selectingStart)Land(Area*8,false);
                    else {ShelfClose();SetPlace(region==Beta.Math?Beta.Start:Beta.Arrival,0);}
                    Say("拠点でひと休み。復習ノートから、また挑戦できるよ。");break;
                case "rdwear":
                    if(climbing)ShelfClose();
                    else Land(logbook.Score(chosen)>0?chosen:Area*8,false);
                    Cue("molt");mood=Mood.Molt;moodUntil=now+2.7f;
                    break;
                case "rdcross":
                    if(logbook.Cross(chosen))Land(canopy.Bridge(chosen),true,true);
                    break;
                case "rdtravel":
                    if(selectingStart)Land(chosen,false);
                    else {afterSheet=desk;Sheet(Desk.Travel);}
                    break;
                case "rdground": Land(Area*8,false);break;
                case "rdgate": if(logbook.Score(chosen)>0||logbook.Walked(chosen))Land(chosen,true,true);break;
                case "rdnotes":ShowErrors();break;
                case "rdall":showAll=true;reviewIndex=0;FindErrors();break;
                case "rdpending":showAll=false;reviewIndex=0;FindErrors();break;
                case "rdprev":if(reviews.Count!=0)reviewIndex=(reviewIndex+reviews.Count-1)%reviews.Count;break;
                case "rdfollow":if(reviews.Count!=0)reviewIndex=(reviewIndex+1)%reviews.Count;break;
                case "rdstudy":chosen=reviews[reviewIndex]/3;ReadTopic();break;
                case "rdretry":
                    chosen=reviews[reviewIndex]/3;
                    StartLeaf(reviews[reviewIndex]%3,false);break;
                case "rdexhibit":ResetSheet();Sheet(Desk.Project);break;
                default:if(desk==Desk.Project)ExhibitAction(key);break;
            }
        }
    }
}
