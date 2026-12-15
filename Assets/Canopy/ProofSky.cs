#if UNITY_EDITOR || UNITY_STANDALONE_OSX
using System;
using System.Collections;
using UnityEngine;

namespace WorldTree
{
    public sealed partial class Journey
    {
        IEnumerator FollowWind(int phase)
        {
            float start=Time.realtimeSinceStartup;
            int checkedGates=0;
            Expect(OnWind&&wind.part==phase,"start cloud run "+phase);
            for(int i=0;i<5;i++)
            {
                int lane=wind.target;
                yield return Tap(lane<0?"windL":lane>0?"windR":"windC");
                if(i==1)
                {
                    while(wind.lap<.38f&&OnWind&&wind.passed==i)yield return null;
                    yield return Snap(phase==0?"06-chase":"11-chase");
                }
                while(wind.passed==i&&OnWind)
                {
                    if(Time.realtimeSinceStartup-start>120)throw new Exception("wind clock "+wind.lap);
                    yield return null;
                }
                if(wind.stars==i+1)checkedGates++;
            }
            Expect(flying==Flight.Clear&&checkedGates==5,"steered through five gates "+phase);
        }
        IEnumerator SkyChallenge()
        {
            yield return Tap("rdstart");yield return Snap("01-routes");
            yield return Tap("rdGroup5");yield return Tap("rdField39");yield return Tap("rdHeight7");yield return Tap("rdtravel");
            yield return Snap("02-origin");
            Vector3 origin=actor.position;int source=standing;
            var look=avatar.localRotation;
            yield return Tap("windRace");yield return Snap("03-whale");
            Expect(InSky&&windExam&&source==chosen,"original chapter is the arena");
            yield return Tap("windGo");yield return Tap("windStop");float before=wind.lap;
            yield return Snap("04-pause");
            Expect(flying==Flight.Waiting&&before==wind.lap,"pause holds sky position");
            yield return Tap("windGo");
            float start=Time.realtimeSinceStartup;
            while(OnWind)
            {
                if(Time.realtimeSinceStartup-start>90)throw new Exception("sky timeout");
                yield return null;
            }
            Expect(flying==Flight.Lost&&logbook.Bells==0&&logbook.correct==0,"no passive reward");
            yield return Snap("05-loss");
            yield return Tap("windAgain");yield return FollowWind(0);
            yield return Snap("07-clear");
            yield return Tap("windQuiz");
            Expect(desk==Desk.Duel&&trialIndex==0&&windExam&&Paired,"opening two questions");
            yield return Snap("08-interlude");
            yield return Tap("rdpick"+Current.key);
            Expect(logbook.correct==0&&logbook.pending==0&&trialIndex==1,"no partial reward");
            yield return Tap("rdpick"+Current.key);
            Expect(InSky&&wind.part==1&&windExam&&trialIndex==2,"preserve answers through action");
            yield return Snap("09-second");
            yield return Tap("windGo");yield return FollowWind(1);
            yield return Snap("12-finish");yield return Tap("windQuiz");
            for(int k=2;k<5;k++)yield return Tap("rdpick"+((Current.key+(k==4?1:0))%4));
            Expect(windExam&&desk==Desk.Trial&&trialHits==4&&logbook.Bells==1&&logbook.HasBell(source)
                &&logbook.correct==4&&logbook.pending==1&&logbook.mastered==1,"four hits in complete sky trial");
            yield return Snap("13-bell");
            yield return Tap("windRetry");yield return Tap("windGo");yield return Tap("windStop");yield return Tap("back");
            Expect(page==Page.Field&&standing==source&&avatar.parent==actor&&avatar.localRotation==look&&
                Vector3.Distance(actor.position,origin)<.01f&&!windExam&&logbook.Bells==1&&logbook.exams[source]==1,
                "abandon restores camera actor and original record");
            yield return Snap("14-return");yield return Tap("rdhistory");yield return Snap("15-ledger");
            yield return Tap("rdsave");yield return Tap("rdconfirm");
            Expect(stored!=null&&stored.Valid()&&stored.Bells==1&&stored.HasBell(source),"bell retained");
        }
    }
}
#endif
