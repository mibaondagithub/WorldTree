#if UNITY_EDITOR || UNITY_STANDALONE_OSX
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Phase=UnityEngine.InputSystem.TouchPhase;

namespace WorldTree
{
    // The scenarios use the actual HUD and the Input System. Test timeouts and falls
    // deliberately inject a clock offset and an unsafe position, respectively.
    public sealed partial class Journey
    {
        IEnumerator PinchGesture(bool map)
        {
            Vector2 start=new Vector2(ui.X+(map?-220:72),ui.Y+136);
            Vector2 other=start+Vector2.right*102;
            float initial=map?mapRange:range;
            int a=++finger,b=++finger;
            SendPoint(a,start,Phase.Began);yield return null;yield return null;
            SendPoint(b,other,Phase.Began);yield return null;yield return null;
            Expect(lookId==a&&pinchId==b,"two independent touches");
            for(int i=1;i<=9;i++)
            {
                var move=Vector2.right*i*7;
                SendPoint(a,start-move,Phase.Moved);
                SendPoint(b,other+move,Phase.Moved);
                yield return null;
            }
            yield return null;
            Expect((map?mapRange:range)<initial-1,"pinch zoom "+page);
            SendPoint(a,start-Vector2.right*63,Phase.Canceled);
            SendPoint(b,other+Vector2.right*63,Phase.Canceled);
            yield return null;yield return null;
            Expect(!lookId.HasValue&&!pinchId.HasValue&&stick==Vector2.zero,"pinch released");
        }
        IEnumerator KeyH()
        {
            InputSystem.QueueStateEvent(proofKeys,new KeyboardState(Key.H));
            yield return null;yield return null;
            InputSystem.QueueStateEvent(proofKeys,new KeyboardState());
            yield return null;yield return null;
        }
        IEnumerator MoveAcross(float target)
        {
            var from=new Vector2(120,ui.H-135);
            var dir=Mathf.Sign(target-actor.position.x);
            int f=++finger;
            float t=Time.unscaledTime;
            var end=from+Vector2.right*(dir*85);
            SendPoint(f,from,Phase.Began);yield return null;yield return null;
            SendPoint(f,end,Phase.Moved);yield return null;
            while((target-actor.position.x)*dir>.01f)
            {
                if(Time.unscaledTime-t>4)throw new Exception("blocked lateral motion");
                yield return null;
            }
            SendPoint(f,end,Phase.Ended);yield return null;yield return null;
        }
        IEnumerator SimultaneousAnswers()
        {
            int start=history.Count;
            yield return new WaitForSecondsRealtime(.255f);
            Vector2 a=ui.Center("answer2"),b=ui.Center("answer0");
            int i=++finger,j=++finger;
            SendPoint(i,a,Phase.Began);yield return null;yield return null;
            SendPoint(j,b,Phase.Began);yield return null;yield return null;
            SendPoint(j,b,Phase.Ended);yield return null;yield return null;
            Expect(history.Count==start && page==Page.Battle,"other finger cannot answer");
            SendPoint(i,a,Phase.Ended);yield return null;yield return null;
            Expect(history.Count==start+1&&page==Page.Defeat&&!resolved.correct&&resolved.choiceId=="v01.c","one grade for two touches");
        }
        IEnumerator ResetAndBegin(bool alternate)
        {
            yield return Tap("pause");yield return Tap("confirm");yield return Tap("reset");
            if(startCanal!=alternate)yield return Tap("origin");
            yield return Tap("start");
            Expect(fox.TailCount==1&&!fox.Crowned&&!lifetime,"one tail in new session");
            Expect(trials.Errors.Count==0 && history.Count==0 && stage==0 && !returned && !mastered && !unlocked && subject==null,"all travel data cleared");
        }
        IEnumerator PortraitCheck()
        {
            yield return ResetAndBegin(true);
            yield return Tap("fight");yield return Correct(1,"canal");
            yield return To(49.37f);
            yield return Drag(new Vector2(ui.X+104,ui.Y-50),new Vector2(186,31));
            yield return Snap("by-wheel");
            var pos=actor.position;var look=yaw;int progress=progressVersion;
            yield return Tap("status");yield return Snap("water-fin");
            Expect(cam.cullingMask==portraitMask&&moonBase.gameObject.activeInHierarchy,"portrait sky and platform");
            Expect(charms!=null&&charms.Length==6&&
                   Array.TrueForAll(charms,c=>c&&!c.gameObject.activeSelf&&c.gameObject.layer==avatar.gameObject.layer),
                   "six inactive canopy marks inherit traveller layer in valley");
            var body=actor.GetComponentsInChildren<MeshRenderer>(true);
            var carp=guardians[1].GetComponentsInChildren<MeshRenderer>(true);
            Expect(body.Length>0&&carp.Length>0&&
                   Array.TrueForAll(body,r=>(portraitMask&(1<<r.gameObject.layer))!=0)&&
                   Array.TrueForAll(carp,r=>(portraitMask&(1<<r.gameObject.layer))==0)&&
                   Array.Exists(body,r=>r.isVisible),"body in view mask and carp excluded");
            yield return Tap("compare");yield return Snap("body-compare");yield return Tap("back");
            yield return Snap("water-return");
            yield return Tap("field");yield return Snap("back-to-wheel");
            Expect(cam.cullingMask==fieldMask&&!moonBase.gameObject.activeSelf,"return to field mask");
            Expect(actor.position==pos&&yaw==look&&progressVersion==progress&&stage==1&&!unlocked,"portrait preserves wheel position, camera and fins");
            yield return Tap("fight");yield return Tap("answer1");yield return Snap("repeat-win");
            yield return Tap("next");
            Expect(page==Page.Field&&stage==1&&lessonsDone==1,"portrait never grants an extra level");
            yield return Drag(new Vector2(ui.X+104,ui.Y-50),new Vector2(316,-29));
            yield return Snap("through-carp");
            Expect(obstacles[1].Clear,"carp yields to the camera");
            yield return Tap("compass");yield return Snap("carp-restored");
            Expect(!obstacles[1].Clear,"carp visible from the path");
        }

        IEnumerator Regression()
        {
            yield return Tap("status");yield return Snap("r25-newborn");yield return Tap("field");
            yield return KeyH();Expect(noHud,"H hides");
            yield return KeyH();Expect(!noHud,"H restores");
            yield return PinchGesture(false);
            yield return Tap("map");yield return new WaitForSecondsRealtime(1.2f);
            yield return PinchGesture(true);
            yield return Tap("north");
            for(int i=0;i<7;i++)
            {
                yield return Tap("layer"+i);
                Expect(filter==i,"layer "+i);
                Expect(Array.TrueForAll(pins,r=>r.width>0),"eight visible labels "+i);
                yield return Snap("r0"+i+"-map");
            }
            yield return Tap("layer2");yield return Tap("fieldPin4");
            Expect(focus==4,"pick a field from the register");
            yield return Tap("density");yield return Tap("larger");yield return Tap("larger");
            yield return Drag(new Vector2(ui.X-42,ui.Y+106),new Vector2(248,198),39);
            yield return Snap("r07-focused");
            Expect(smallLabels&&Array.FindAll(pins,r=>r.width>0).Length==1,"one label at close range");
            yield return Tap("density");
            Expect(!smallLabels&&Array.TrueForAll(pins,r=>r.width>0),"eight labels when orbited");
            yield return Snap("r08-orbit");
            yield return Tap("back");yield return new WaitForSecondsRealtime(1.25f);
            Expect(page==Page.Field&&range<4,"map returns to close-up");
            yield return Tap("pause");yield return Tap("home");
            yield return To(3);
            yield return MoveAcross(.8f);
            Expect(near=="read","reach stele on foot");
            yield return Tap("read");yield return Snap("r10-stone");
            yield return Tap("unit0");yield return Tap("back");
            Expect(page==Page.Stone,"return from lesson to stele");
            yield return Tap("back");
            yield return MoveAcross(-.45f);
            Expect(near=="fight","walk to owl");
            yield return Tap("fight");
            yield return SimultaneousAnswers();
            yield return Tap("retry");yield return Tap("answer2");yield return Tap("review");
            yield return Tap("answer0");
            Expect(page==Page.Defeat && lesson.id=="u01" && !unlocked,"loss during prerequisite");
            yield return Tap("teach");
            yield return Tap("type");
            string phrase="どこから見直せばいいのかな？";
            for(int i=0;i<MaxDraft+4;i++){InputSystem.QueueTextEvent(hardware,phrase[i%phrase.Length]);yield return null;}
            yield return null;
            Expect(draft.Length==MaxDraft,"long Japanese input capped");
            yield return Snap("r11-long");
            yield return Tap("saved");
            Expect(response?.mode=="saved"&&draft.Length==MaxDraft,"saved hint leaves typed question intact");
            yield return Snap("r12-help");
            yield return Tap("retryNote");yield return Correct(2,"");
            Expect(page==Page.Battle&&lesson.id=="v01"&&!unlocked,"tutor retry returns from unit to v01");
            yield return Correct(0,"",false);
            Expect(page==Page.Field && region==Beta.Math && unlocked && mathScore==2,"decline warp after win");
            yield return To(3);
            yield return Tap("fight");yield return Tap("answer2");
            Expect(trials.Errors.Count==4 && CorrectAfter(trials.Errors[0]) && CorrectAfter(trials.Errors[2]) && !CorrectAfter(trials.Errors[3]),"notebook chronology after relapse");
            yield return Tap("notes");yield return Snap("r13-order");
            yield return Tap("nextNotes");yield return Snap("r14-page");yield return Tap("prevNotes");
            yield return Tap("noted3");yield return Tap("saved");yield return Tap("retryNote");
            yield return Correct(0,"",false);
            Expect(mathScore==2&&CorrectAfter(trials.Errors[3]),"replayed v01 never rewards twice");
            yield return Tap("journal");yield return Tap("exam");yield return Tap("hint");yield return Tap("back");
            Expect(page==Page.Field&&!inExam&&!mastered,"exam abort");
            yield return Tap("journal");yield return Tap("exam");
            yield return Correct(0,"");yield return Correct(0,"");yield return Correct(1,"");
            yield return Tap("answer0");yield return Tap("next");yield return Tap("answer3");yield return Tap("next");
            Expect(page==Page.Results&&exam.Count==5&&exam.Score==3&&!mastered&&unlocked,"three of five is not mastery");
            yield return Snap("r15-results");yield return Tap("field");
            Expect(fox.TailCount==3,"three tails after exam");
            yield return Snap("r23-three");yield return Tap("status");
            yield return Snap("r24-detail");yield return Tap("timespan");
            Expect(lifetime,"affinity totals");yield return Snap("r26-total");
            yield return Tap("timespan");yield return Tap("field");
            yield return Tap("map");yield return new WaitForSecondsRealtime(1.15f);
            yield return Tap("layer3");yield return Snap("r18-gaps");
            Expect(remedial>=0&&needsReview[remedial]&&advice>=0&&!visitedBridge,"latest gaps and walking history");
            yield return Tap("layer5");yield return Snap("r19-study");
            yield return Tap("back");yield return new WaitForSecondsRealtime(1.15f);
            yield return To(3);yield return Tap("fight");yield return Correct(0,"",true);
            yield return Tap("compass");yield return To(-5);
            Expect(!returned,"one-way after warp is not a walking tour");
            yield return ResetAndBegin(true);
            yield return Tap("fight");yield return Correct(1,"r16-canal");
            Expect(stage==1&&traits==Marks.Physics&&!unlocked&&mathScore==0&&physicsScore==1,"canal first yields fins without warp");
            yield return To(28);yield return Tap("pause");yield return Tap("home");
            Expect(region==Beta.Math&&!returned,"half bridge and rescue never earns round trip");
            var before=actor.position;
            actor.position=before+Vector3.down*20;
            yield return null;yield return null;
            Expect(Vector3.Distance(before,actor.position)<.02f && IsSafe(actor.position),"forced fall returns to safe position");
            yield return Snap("r17-rescue");
            yield return ResetAndBegin(false);
        }

        IEnumerator ExploreAll()
        {
            Fields.Validate();
            var original=actor.position;
            int rev=progressVersion,visits=0,open=0;
            yield return Tap("map");yield return new WaitForSecondsRealtime(1.1f);
            yield return Tap("layer2");
            for(int b=0;b<Fields.Index.Length;b++)
            {
                yield return Tap("fieldPin"+b);
                var group=Fields.Index[b];
                Expect(Branch==b&&leaf==0&&member<0,"branch "+(b+1));
                yield return Snap("c-branch"+(b+1));
                for(int j=0;j<group.Length;j++)
                {
                    if(j==PerLeaf)
                    {
                        yield return Tap("turnLeaf");
                        yield return Snap("c-more"+(b+1));
                    }
                    yield return Tap("catalogRow"+(j%PerLeaf));
                    var e=group[j];
                    Expect(Branch==b&&member==j&&ui.Hits.Exists(h=>h.Key=="showRegion")==(e.Region>=0),"read "+e.Code);
                    visits++;if(e.Region>=0)open++;
                    if(j==0||j==2&&b==0||b==1&&j==9)yield return Snap("c-page"+e.Code.Replace(".","-"));
                    yield return Tap("itemClose");
                }
            }
            yield return Tap("fieldPin0");yield return Tap("catalogRow0");
            yield return Tap("itemPrev");Expect(member==6&&leaf==1,"page wrap backward");
            yield return Tap("itemNext");yield return Tap("itemNext");yield return Tap("itemNext");
            Expect(member==2&&leaf==0,"page wrap forward");
            yield return Tap("showRegion");
            Expect(focus==7&&filter==3&&visits==42&&open==2,"42 listed two playable");
            yield return Tap("back");yield return new WaitForSecondsRealtime(1.3f);
            Expect(page==Page.Field&&actor.position==original&&progressVersion==rev&&!markedPhysics&&!unlocked,"index is read only");
            yield return Tap("pause");if(!quiet)yield return Tap("offline");yield return Tap("resume");
            // Independently calculated test gestures in chapter order.
            int[] answers={2,2,1,2,1,3,0,0,1,1,2,0};
            int solved=0;
            for(int i=0;i<4;i++)
            {
                foreach(string id in units[i])
                {
                    yield return Tap("journal");yield return Tap("unit"+i);
                    if(id==units[i][0])yield return Snap("c-lesson"+i);
                    yield return Tap("learn"+id);
                    Expect(lesson.id==id&&!inExam&&page==Page.Battle,"practice "+id);
                    int correct=answers[solved];
                    int wrong=(correct+1)%lesson.choices.Length;
                    yield return Tap("answer"+wrong);yield return Tap("teach");yield return Tap("saved");
                    Expect(response!=null&&response.mode=="saved"&&subject.questionId==id,"saved clue "+id);
                    yield return Snap("clue-"+id);
                    yield return Tap("retryNote");yield return Correct(correct,solved==7?"c-star":"");
                    solved++;
                    Expect((solved>=8)==fox.Crowned,"star ring threshold "+solved);
                    Expect(page==Page.Field&&lessonsDone==solved&&trials.Errors.Count==solved&&CorrectAfter(subject),"reviewed "+id);
                }
            }
            yield return Tap("map");yield return new WaitForSecondsRealtime(1.2f);
            yield return Tap("layer3");
            Expect(advice<0&&remedial<0&&mathScore==6&&physicsScore==6&&!mastered&&!markedPhysics&&stage==4&&traits==(Marks.Math|Marks.Physics)&&fox.Crowned,"all practice without exam or travel");
            yield return Snap("c-complete");yield return Tap("layer5");yield return Snap("c-plan");
            yield return Tap("back");yield return new WaitForSecondsRealtime(1.2f);
            yield return Tap("status");yield return Snap("c-earned");
            Expect(fox.StarVisible(cam),"ring in status view");
            yield return Tap("field");yield return Snap("c-outdoors");
            yield return Tap("journal");yield return Tap("notes");
            for(int i=0;i<3;i++)yield return Tap("nextNotes");
            Expect(wrongPage==3&&trials.Errors.Count==12,"four pages of notes");
            yield return Tap("noted0");Expect(subject.attemptId=="act1","old note still linked");
            yield return Tap("saved");yield return Tap("retryNote");yield return Correct(2,"");
            Expect(lessonsDone==12&&mathScore==6&&trials.Errors.Count==12,"old retry no duplicate");
            yield return ResetAndBegin(false);
        }

        IEnumerator TutorInterruptions()
        {
            yield return To(3);
            yield return Tap("fight");yield return Tap("answer2");yield return Tap("teach");
            yield return Tap("submit");
            Expect(waiting,"model query pending");
            var first=requestKey;
            yield return Tap("back");
            Expect(!waiting&&page==Page.Defeat&&guide.Saved(first,subject,subjectLesson)==null,"leave cancels inference");
            yield return Tap("teach");yield return Tap("submit");
            Expect(waiting&&first!=requestKey,"second request distinct");
            started-=ReplyLimit+1;
            yield return null;yield return null;
            Expect(!waiting&&response?.mode=="saved"&&notice.StartsWith("時間内"),"injected timeout uses saved hint");
            yield return Snap("r20-timeout");
            yield return Tap("submit");
            Expect(waiting,"model retries after fallback");
            yield return Tap("saved");
            Expect(response?.mode=="saved"&&!waiting,"opt out while in flight");
            yield return Tap("submit");
            var current=requestKey;
            float t=Time.realtimeSinceStartup;
            while(waiting&&Time.realtimeSinceStartup-t<ReplyLimit+3)yield return null;
            Expect(response!=null && response.requestId==current && current!=first && response.mode=="live","fresh answer on following request");
            yield return Snap("r21-reconnected");
            yield return Tap("submit");yield return Tap("back");yield return Tap("field");
            yield return ResetAndBegin(false);
            yield return new WaitForSecondsRealtime(4.8f);
            yield return Tap("ask");
            Expect(subject==null&&!waiting&&response==null&&trials.Errors.Count==0&&mathScore==0,"no stale answer in fresh session");
            yield return Snap("r22-clean");
        }
    }
}
#endif
