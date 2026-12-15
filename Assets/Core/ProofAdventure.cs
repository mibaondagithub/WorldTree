#if UNITY_EDITOR || UNITY_STANDALONE_OSX
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace WorldTree
{
    public sealed partial class Journey
    {
        partial void TraceAnswer(Attempt a)
        {
            if(string.IsNullOrEmpty(proof))return;
            Debug.Log($"WT answer {a.attemptId} {lesson.id}.{a.version} {a.choiceId} {a.outcome} at={origins[a.attemptId].position:F3} result={actor.position:F3} hint={a.hintUsed} notes={trials.Errors.Count} gate={unlocked} progress={progressVersion} new={gain} points={mathScore}/{physicsScore} stage={stage} traits={traits}");
        }
        partial void TraceHint(Hint h)
        {
            if(string.IsNullOrEmpty(proof))return;
            if(h.mode=="live")Debug.Log("WT local route "+(Application.isEditor?"editor/in-process":"Mac/bundled-pipe"));
            Debug.Log($"WT hint {h.attemptId} request={h.requestId} mode={h.mode} source={h.sourceIds[0]} suggested={h.suggestedConceptIds[0]} ms={latency}");
        }
        partial void ExtendedRoute(ref IEnumerator extra)
        {
            if(scenario=="walk")return;
            extra=Learning(scenario=="live",scenario=="offline2"||scenario=="review");
        }
        IEnumerator Correct(int i,string name,bool go=false)
        {
            yield return Tap("answer"+i);
            Expect(page==Page.Victory&&resolved.correct,"victory "+lesson.id);
            if(name!="")yield return Snap(name+"-win");
            if(molted)
            {
                yield return Tap("next");
                Expect(page==Page.Molt,"molt "+stage);
                int tails=Mathf.Min(stage,3);
                Expect(fox.TailCount==tails,"visible tails "+tails);
                Expect(fox.Crowned==(stage==4),"star ring only on fourth molt");
                if(name!="")yield return Snap(name+"-molt");
                if(stage>=4)Expect(fox.StarVisible(cam),"ring in molt view");
            }
            yield return Tap(go?"warp":"next");
        }
        IEnumerator Learning(bool live,bool review)
        {
            Trials.SelfTest();Evolution.SelfTest();Guide.SelfTest();
            Expect(lessonsDone==0 && history.Count==0&&!unlocked&&!mastered,"three self-tests passed, fresh session");
            yield return Tap("pause");
            yield return Tap("help");yield return Snap("12-guide");yield return Tap("back");
            yield return Tap("vol-");yield return Tap("vol+");
            if(!live&&!quiet)yield return Tap("offline");
            Expect(quiet!=live,"policy "+(quiet?"saved only":"local model enabled"));
            yield return Snap("13-pause");
            yield return Tap("resume");
            yield return To(3,"14-familiar");
            yield return Tap("fight");
            Expect(lesson.id=="v01"&&page==Page.Battle,"meadow encounter");
            yield return Snap("15-battle");
            yield return new WaitForSecondsRealtime(.56f);
            yield return Tap("answer2");
            Expect(resolved!=null && page==Page.Defeat&&!resolved.correct&&trials.Errors.Count==1&&!unlocked&&!mastered&&mathScore==0&&Mathf.Abs(actor.position.z-Beta.Start.z)<.01f,"60 miss, single note, checkpoint, no perk");
            yield return Snap("16-defeat");
            yield return Tap("notes");yield return Snap("17-notes");yield return Tap("noted0");
            Expect(page==Page.Tutor&&subject.attemptId=="act1","open correct error");
            yield return Snap("18-inquiry");
            if(live)
            {
                yield return Tap("type");
                Expect(editing && hardware!=null,"open text editor");
                const string query="分で割ったのに、どうして違うの？";
                foreach(char c in query){InputSystem.QueueTextEvent(hardware,c);yield return null;}
                yield return null;
                Expect(draft==query&&draft!=Suggestion,"free Japanese committed through Input System");
                yield return Snap("18-typed");
            }
            yield return Tap("submit");
            float then=Time.realtimeSinceStartup;
            while(waiting && Time.realtimeSinceStartup-then<ReplyLimit+3)yield return null;
            yield return Snap("19-advice");
            Expect(response!=null&&response.mode==(live?"live":"saved")&&response.attemptId=="act1"&&trials.Errors[0].hintUsed,"mode & error linked to hint");
            Expect(trials.Errors.Count==1&&!unlocked&&lessonsDone==0,"hint does not score or duplicate");
            yield return Tap("studyTopic");yield return Snap("20-study");
            yield return Tap("back");yield return Tap("back");
            Expect(page==Page.Notes,"return to notebook");
            yield return Tap("back");yield return Tap("retry");yield return Tap("answer2");
            Expect(page==Page.Defeat&&trials.Review("v01")=="u01"&&trials.Errors.Count==2&&trials.Errors[1].hintUsed,"second miss suggests seconds");
            yield return Snap("21-prerequisite");
            if(review)
            {
                yield return Tap("review");
                Expect(lesson.id=="u01"&&!unlocked,"optional bridge exercise");
                yield return Snap("22-review");yield return Correct(2,"22-review");
                Expect(!unlocked&&mathScore==1&&lesson.id=="v01"&&page==Page.Battle,"prerequisite returns, no shortcut");
            }
            else yield return Tap("retry");
            yield return Snap("23-retry");
            yield return Correct(0,"24-meadow",true);
            Expect(unlocked&&page==Page.Field&&region==Beta.Physics&&trials.Unlocked&&!mastered&&Mathf.Abs(actor.position.z-Beta.Arrival.z)<.05f,"first win to wheel; mastery separate");
            yield return Snap("25-warp");
            var dest=actor.position;int rev=progressVersion;
            yield return Tap("map");yield return new WaitForSecondsRealtime(1.17f);
            yield return Tap("layer6");yield return Snap("26-shortcut");
            yield return Tap("back");yield return new WaitForSecondsRealtime(1.17f);
            Expect(Vector3.Distance(dest,actor.position)<.1f&&progressVersion==rev&&unlocked&&Mathf.Abs(yaw-Beta.WarpYaw)<.05f,"shortcut persists and camera returns");
            yield return Tap("fight");
            Expect(lesson.id=="v03","transfer problem");
            yield return Snap("27-transfer");
            yield return Correct(1,"28-canal");
            Expect(mathScore==(review?2:1)&&physicsScore==1&&unlocked&&stage>=2,"new domain, growth");
            if(!review)Expect(traits==(Marks.Math|Marks.Physics),"retained first trait and gained second");
            yield return Tap("status");yield return Snap("29-form");
            yield return Tap("compare");
            Expect(demos[0].growth.Stage==demos[1].growth.Stage&&demos[0].growth.BodyXp==demos[1].growth.BodyXp&&demos[0].growth.Traits!=demos[1].growth.Traits,"different histories at 8000 XP");
            yield return Snap("30-twins");yield return Tap("back");yield return Tap("field");
            yield return Tap("journal");yield return Snap("31-book");yield return Tap("exam");
            yield return Correct(0,"");
            Expect(!gain&&mathScore==(review?2:1)&&exam.Count==1,"replayed question gives no extra reward");
            yield return Snap("32-true");
            yield return Correct(0,"32-exam");
            yield return Correct(1,"");
            yield return Correct(3,"33-length");
            yield return Tap("answer3");
            Expect(inExam&&page==Page.Defeat&&trials.Errors.Count==3,"exam error goes in notebook");
            yield return Tap("next");
            Expect(page==Page.Results&&exam.Score==4&&mastered&&unlocked,"exam mastered with 4/5");
            yield return Snap("34-results");
            yield return Tap("notes");yield return Snap("35-record");yield return Tap("back");
            yield return Tap("field");yield return Tap("quest");yield return Snap("36-quests");
            if(JourneyComplete)
            {
                var where=actor.position;
                int beforeCard=progressVersion;
                yield return Tap("postcard");yield return Snap("36-postcard");
                Expect(page==Page.Postcard&&progressVersion==beforeCard&&where==actor.position,"postcard preserves progress");
                if(film==null)
                {
                    yield return Tap("back");
                    Expect(page==Page.Quest&&progressVersion==beforeCard&&where==actor.position,"read the postcard again");
                    yield return Tap("postcard");
                }
            }
            else Expect(!ui.Hits.Exists(h=>h.Key=="postcard"),"needs full trip to see postcard");
            yield return Tap("field");
            yield return Tap("map");yield return new WaitForSecondsRealtime(1.15f);
            yield return Tap("layer0");yield return Snap("37-master");yield return Tap("back");yield return new WaitForSecondsRealtime(1.15f);
            yield return Tap("pause");yield return Tap("home");yield return Tap("pause");
            yield return Tap("confirm");yield return Snap("38-reset");yield return Tap("reset");
            Expect(page==Page.Title,"restart");
            yield return Tap("origin");yield return Tap("start");
            Expect(page==Page.Field&&region==Beta.Physics&&trials.Errors.Count==0&&!unlocked&&!mastered&&stage==0&&traits==Marks.None&&history.Count==0&&subject==null&&mathScore+physicsScore==0,"new start in canal, session clear");
            yield return Snap("39-new");
        }
    }
}
#endif
