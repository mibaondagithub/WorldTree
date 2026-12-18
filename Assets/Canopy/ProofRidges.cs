#if UNITY_EDITOR || UNITY_STANDALONE_OSX
using System;
using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;
using Phase=UnityEngine.InputSystem.TouchPhase;

namespace WorldTree
{
    public sealed partial class Journey
    {
        IEnumerator AcrossRidges(int s)
        {
            int from=standing/8,entry=standing%8;
            int dest=Canopy.Wrap(from+s),k=++finger;
            Vector2 origin=new Vector2(127,ui.H-121),to=origin+Vector2.right*(s*74);
            SendPoint(k,origin,Phase.Began);yield return null;yield return null;
            SendPoint(k,to,Phase.Moved);yield return null;
            float start=Time.realtimeSinceStartup;
            while(Abs(actor.position.x-dest*Terraces.Span)>.36f)
            {
                if(Time.realtimeSinceStartup-start>14)throw new Exception("bridge timeout "+dest+" "+actor.position+" yaw="+yaw);
                yield return null;
            }
            SendPoint(k,to,Phase.Ended);yield return null;yield return null;
            Expect(standing==dest*8+entry&&logbook.Walked(standing),"horizontal walk "+canopy.fields[dest].code+" h="+entry);
            Expect(ridges.Covers(actor.position,logbook),"all five visible ridges complete");
        }
        IEnumerator BranchDemo(bool economy)
        {
            yield return Tap("rdstart");
            Expect(page==Page.Courses&&desk==Desk.Routes&&selectingStart&&logbook.correct==0,"fresh independent atlas");
            int group=economy?4:5,field=economy?29:39,alt=economy?0:7;
            yield return Snap("01-routes");
            yield return Tap("rdGroup"+group);yield return Tap("rdField"+field);yield return Tap("rdHeight"+alt);
            Expect(chosen==field*8+alt,"select "+(economy?"economics":"philosophy"));
            yield return Snap("02-selected");
            yield return Tap("rdexhibit");yield return Tap("labcheck");
            Expect(logbook.AwardCount()==0,"initial workshop state unearned");
            yield return Tap("labA1");yield return Tap(economy?"labB2":"labB1");yield return Tap("labcheck");
            Expect(logbook.AwardCount()==1&&logbook.correct==0,"earned one workshop stamp");
            yield return Snap("03-workshop");yield return Tap("back");
            yield return Tap("rdread");yield return Snap("04-lesson");
            yield return Tap("rdsource");yield return Snap("05-source");yield return Tap("back");
            yield return Tap("rdtravel");
            Expect(climbing&&page==Page.Field&&standing==chosen&&!logbook.Walked(chosen),"chose a free origin");
            yield return Snap("06-landing");
            yield return Tap("hide");yield return Snap("07-plain");yield return Tap("reveal");
            yield return To(Terraces.Base+alt*Terraces.Pace);
            int before=standing;
            yield return AcrossRidges(1);
            yield return Snap("08-nextfield");
            yield return AcrossRidges(-1);
            Expect(standing==before&&logbook.Walked(standing)&&logbook.correct==0,"round trip before any victory");
            int delta=economy?1:-1;
            yield return To(Terraces.Base+(alt+delta)*Terraces.Pace);
            Expect(standing==before+delta&&logbook.Walked(standing),"vertical height change");
            yield return Snap("09-high");
            yield return To(Terraces.Base+alt*Terraces.Pace);
            yield return Drag(new Vector2(ui.X+107,ui.Y),new Vector2(142,-5));
            var pos=actor.position;float facing=yaw;int visits=logbook.visits;
            yield return Tap("map");yield return new WaitForSecondsRealtime(1.27f);
            Expect(page==Page.Map&&member==field-Canopy.Bounds[group]&&Branch==group,"3D tree with exact active branch");
            yield return Snap("10-map");
            yield return Tap("stars");yield return Snap("10a-stars");
            Expect(stars&&starIndex==before,"star chart selected exact lesson");
            float startOrbit=mapYaw;
            yield return Drag(new Vector2(ui.X-170,ui.Y),new Vector2(135,40));
            Expect(Abs(mapYaw-startOrbit)>15&&starIndex==before,"rotate star chart independently");
            yield return Tap("larger");yield return Tap("starNext");
            Expect(starIndex==canopy.Bridge(before),"follow interdisciplinary edge without travel");
            yield return Snap("10b-other");
            yield return Tap("starTab"+group);yield return Tap("starCol"+field);yield return Tap("starRow"+alt);
            Expect(starIndex==before,"star navigation by group, field and height");
            yield return Tap("treeView");yield return Tap("layer0");
            yield return Drag(new Vector2(ui.X-82,ui.Y+93),new Vector2(158,-71));
            yield return Snap("11-progress");yield return Tap("back");yield return new WaitForSecondsRealtime(1.28f);
            Expect(page==Page.Field&&Vector3.Distance(actor.position,pos)<.06f&&Abs(yaw-facing)<.05f&&logbook.visits==visits,"restore high ground and camera");
            yield return Tap("rdduel");yield return Snap("12-quiz");
            int q=selectedQuestion;
            yield return Tap("rdterms");yield return Snap("12a-premise");yield return Tap("rdreturn");
            Expect(desk==Desk.Duel&&selectedQuestion==q&&!aid&&picked<0&&logbook.correct==0,"premise preserves the question");
            yield return Tap("rdpick"+((Current.key+1)%4));
            Expect(desk==Desk.Feedback&&logbook.Error(q)&&logbook.pending==1&&logbook.correct==0,"first defeat and sealed gate");
            yield return Snap("13-defeat");
            yield return Tap("rdspirit");yield return Tap("saved");
            Expect(leafTutor&&replyType=="saved"&&leafReply==Current.hint,"saved only on demand");
            yield return Snap("13a-spirit");yield return Tap("back");
            Expect(desk==Desk.Feedback&&page==Page.Courses&&logbook.pending==1,"return from spirit");
            yield return Tap("rdredo");yield return Tap("rdpick"+((Current.key+2)%4));
            Expect(logbook.Trips(q)==2&&logbook.pending==1,"two wrong, one item for review");
            yield return Tap("rdnotes");yield return Snap("14-notes");
            yield return Tap("rdretry");yield return Tap("rdaid");
            Expect(aid&&logbook.GuidedOnce(q),"saved clue labelled separately");
            yield return Snap("15-hint");yield return Tap("rdpick"+Current.key);
            Expect(logbook.Earned(q)&&firstLight&&logbook.correct==1&&logbook.independent==0&&logbook.pending==0,"retry and unlock");
            yield return Snap("16-win");yield return Tap("rdaward");
            Expect(adorn==group&&logbook.awakened==(1<<group),"mark from actual learning");
            yield return Snap("17-awaken");yield return Tap("rdwear");
            Expect(charms[group].gameObject.activeInHierarchy,"3D mark worn");
            yield return Snap("18-charms");yield return Tap("rdstone");
            yield return Tap("rdask0");yield return Tap("rdpick"+Current.key);
            Expect(!firstLight&&logbook.correct==1,"no double reward");
            int partner=canopy.Bridge(before);
            yield return Tap("rdcross");
            Expect(standing==partner&&Terraces.Leaf(actor.position)==partner&&logbook.crossings==1,"warp after knowledge victory");
            yield return Snap("19-bridge");yield return Tap("rdbacklink");
            Expect(standing==before&&Vector3.Distance(actor.position,pos)<.08f,"optional transfer return");
            yield return Tap("map");yield return new WaitForSecondsRealtime(1.25f);
            yield return Tap("layer6");yield return Snap("19a-gates");
            yield return Tap("stars");yield return Snap("19b-road");
            Expect(stars&&starIndex==before&&logbook.Bridged(before),"traversed route persisted on tree");
            yield return Tap("back");yield return new WaitForSecondsRealtime(1.24f);
            yield return Tap("rdstone");yield return Tap("rdexam");
            yield return Tap("rdpick"+Current.key);yield return Tap("back");
            Expect(logbook.correct==1&&logbook.exams[before]==0,"aborted exam has no side effects");
            yield return Tap("rdexam");
            for(int i=0;i<5;i++)
            {
                if(i==1)yield return Snap("20-paired");
                yield return Tap("rdpick"+((Current.key+(i==4?1:0))%4));
            }
            Expect(desk==Desk.Trial&&trialHits==4&&logbook.Mastered(before)&&logbook.pending==1,"paired mastery threshold");
            yield return Snap("21-report");
            yield return Tap("rdshow4");yield return Snap("22-solution");
            yield return Tap("rdredo");yield return Tap("rdpick"+Current.key);
            Expect(logbook.pending==0&&logbook.correct==5,"review paired test");
            yield return Tap("rdread");yield return Tap("rdroutes");
            yield return Tap("rdhistory");yield return Snap("23-history");
            yield return Tap("rdsave");yield return Snap("24-save");
            yield return Tap("rdconfirm");
            Expect(stored!=null&&stored.correct==5&&stored.Valid(),"temporary bookmark round-trip");
            yield return Tap("back");yield return Tap("back");
            yield return Tap("rdlow");
            Expect(page==Page.Field&&!climbing&&logbook.mastered==1&&lessonsDone==0,"valley preserves book and prologue independence");
            yield return Snap("25-valley");yield return Tap("pause");yield return Tap("confirm");yield return Tap("reset");
            yield return Tap("rdresume");
            Expect(standing==before&&logbook.correct==5&&logbook.Mastered(before)&&logbook.Walked(before)&&logbook.AwardCount()==1,"restore saved branch after return to title");
            yield return Snap("26-resumed");
        }
        IEnumerator FaceBridge(int step)
        {
            yield return Tap(step>0?"rdright":"rdleft");
            int dest=standing/8+step,alt=standing%8,k=++finger;
            float target=Terraces.Span*dest;
            var touch=new Vector2(125,ui.H-132);var held=touch+Vector2.up*(-74);
            SendPoint(k,touch,Phase.Began);yield return null;yield return null;
            SendPoint(k,held,Phase.Moved);yield return null;
            float begin=Time.realtimeSinceStartup;
            bool captured=false;
            while((target-actor.position.x)*step>.14f)
            {
                if(!captured&&Abs(target-actor.position.x)<27f)
                {
                    captured=true;yield return Snap(step>0?"06-crossing":"08-return");
                }
                if(Time.realtimeSinceStartup-begin>18)throw new Exception("bridge arrow "+actor.position+" yaw="+yaw);
                yield return null;
            }
            SendPoint(k,held,Phase.Ended);yield return null;yield return null;
            Expect(standing==dest*8+alt&&logbook.Walked(standing)&&Abs(actor.position.z-Terraces.Base-alt*Terraces.Pace)<.4f,
                "arrow leads from an offset landing to a bridge "+step);
        }
        IEnumerator IndexWalk()
        {
            yield return Tap("rdstart");yield return Snap("01-routes");
            yield return Tap("idx");
            Expect(LookingUp&&results.Count==336&&logbook.read==0,"all 336 chapters searchable");
            yield return Tap("idxNext");Expect(groupPage==1,"next page");yield return Tap("idxPrev");
            yield return Tap("idxWord2");yield return Snap("02-fair");
            Expect(results.Count>=2,"interdisciplinary keyword");
            yield return Tap("idxState");yield return Tap("idxState");
            Expect(results.Count==0&&stateKey==2,"no errors yet");
            yield return Tap("idxReset");yield return Tap("idxWord1");
            yield return Tap("idxMore");yield return Tap("idxMore");
            Expect(results[0]==29*8+1&&levelKey==1,"middle-school economics");
            yield return Snap("03-economics");yield return Tap("idxRead0");
            Expect(Topic.title.Contains("機会費用")&&logbook.read==1,"jump from keyword to text");
            yield return Tap("back");Expect(LookingUp&&queryText=="経済"&&levelKey==1,"remember search on return");
            yield return Tap("idxReset");yield return Tap("idxWrite");
            Expect(editing,"keyword entry");
            foreach(char c in "５．２ 機会費用")CommitChar(c);
            yield return null;yield return null;
            yield return Tap("idxList");
            Expect(!editing&&results.Count==1&&results[0]==29*8+1,"full-width code plus keyword");
            yield return Snap("04-search");yield return Tap("idxRead0");yield return Tap("rdtravel");
            Expect(climbing&&standing==29*8+1&&logbook.correct==0&&draft.Length==0,"no search text in tutor");
            yield return Snap("05-harbour");
            yield return FaceBridge(1);yield return Snap("07-adjacent");yield return FaceBridge(-1);
            Expect(standing==29*8+1&&logbook.crossings==0&&logbook.correct==0,"return only by walking");
            yield return Tap("rdhike");yield return Snap("09-home");
            yield return Tap("pause");yield return Tap("rdquicksave");yield return Tap("rdconfirm");
            Expect(stored!=null&&stored.bookmark==standing&&stored.read==1,"save from pause");
            yield return Tap("back");yield return Tap("back");
            yield return Tap("pause");yield return Tap("confirm");yield return Tap("reset");
            yield return Tap("rdstart");yield return Tap("rdread");yield return Tap("rdroutes");yield return Tap("back");
            Expect(desk==Desk.Departure&&logbook.read==1,"protect progress before first landing");
            yield return Snap("10-leaving");yield return Tap("back");
            Expect(desk==Desk.Routes&&logbook.read==1,"keep unsaved reading");
            yield return Tap("back");yield return Tap("rddrop");yield return Tap("rdresume");
            Expect(page==Page.Field&&climbing&&standing==233&&logbook.read==1,"prior bookmark intact");
        }

        void ReportEdges()
        {
            Debug.Log("WT edges prepared="+ridges.Prepared+" late="+ridges.Late+" resumed="+ridges.Resumed+
                      " peakMs="+ridges.PeakSliceMs.ToString("F3",System.Globalization.CultureInfo.InvariantCulture));
        }
        IEnumerator CrossBack()
        {
            yield return Tap("rdstart");yield return Snap("01-routes");
            yield return Tap("rdtravel");yield return To(Terraces.Base);
            int origin=standing;
            int step=0;
            foreach(int dir in new[]{1,-1,-1,1,1,-1,1,-1})
            {
                yield return AcrossRidges(dir);
                yield return Snap("bridge-"+(++step));
            }
            ReportEdges();
            Expect(standing==origin&&logbook.crossings==0&&logbook.correct==0,"reversed and looped both ways");
            Expect(ridges.Prepared+ridges.Late==8&&ridges.Resumed>=4,"parked edges on reversal");
        }
        IEnumerator Trek()
        {
            yield return Tap("rdstart");yield return Snap("01-routes");
            yield return Tap("rdtravel");
            yield return To(Terraces.Base);
            for(int f=0;f<Canopy.Count;f++)
            {
                int h=f%2==0?7:0;
                Expect(standing/8==f&&logbook.correct==0&&logbook.crossings==0,"entry on foot "+f);
                yield return To(Terraces.Base+Terraces.Pace*h);
                for(int i=0;i<8;i++)Expect(logbook.Walked(f*8+i),"marker "+f+"."+i);
                yield return Snap("peak-"+f.ToString("00"));
                yield return AcrossRidges(1);
            }
            ReportEdges();
            Expect(ridges.Prepared+ridges.Late==42,"all edges counted");
            Expect(standing==0&&logbook.visits==336&&logbook.correct==0&&logbook.crossings==0,"full ring 336 sites and no warp");
            yield return Tap("rdhistory");yield return Snap("90-ledger");
        }
        IEnumerator PanoramaTour()
        {
            yield return Tap("rdstart");yield return Snap("01-routes");yield return Tap("rdtravel");
            int[] fields={0,1,2,8,13,16,17,19,24,29,34,39,40,41};
            for(int i=0;i<fields.Length;i++)
            {
                int f=fields[i],g=canopy.fields[f].group;
                string k="field-"+f.ToString("00");
                yield return Tap("rdlibrary");yield return Tap("rdGroup"+g);yield return Tap("rdField"+f);
                yield return Tap("rdHeight7");yield return Snap(k+"-guide");
                yield return Tap("rdread");yield return Snap(k+"-text");yield return Tap("rdsource");yield return Snap(k+"-research");
                yield return Tap("back");yield return Tap("rdask2");yield return Tap("rdaid");yield return Snap(k+"-ask");
                yield return Tap("rdpick"+Current.key);yield return Tap("rdread");
                yield return Tap("rdtravel");yield return Tap("rdgate");
                Expect(standing==8*f+7&&logbook.Score(standing)==1,"land at research height");
                yield return Tap("hide");yield return Snap(k+"-peak");yield return Tap("reveal");
                yield return Tap("rdlibrary");yield return Tap("rdtravel");yield return Tap("rdground");
                yield return Tap("hide");yield return Snap(k+"-plain");yield return Tap("reveal");
                yield return Tap("quarter");yield return Snap(k+"-view");yield return Tap("quarter");
                Expect(PrivateMusic&&scoreId>=1&&scoreId<=ScoreBag.Count&&ScorePlaying,"playlist in region "+g);
            }
            yield return Tap("rdhistory");yield return Snap("90-ledger");
            for(int i=0;i<6;i++)
            {
                yield return Tap("rdaward");yield return Tap("rdwear");
                Expect(BodyStage==new[]{1,2,2,3,3,4}[i]&&stage==0,"mountain form "+i);
                if(i==1||i==3||i==5)
                {
                    yield return Tap("hide");yield return Snap("shape-"+(i+1));yield return Tap("reveal");
                }
                yield return Tap("rdhistory");
            }
            Expect(logbook.awakened==63&&fox.Crowned,"accumulate all six history marks");
            Expect(charms.Length==6&&Array.TrueForAll(charms,c=>c&&c.gameObject.activeSelf&&
                (portraitMask&(1<<c.gameObject.layer))!=0),"six equipped marks share the portrait mask");
            yield return Tap("back");yield return Tap("back");yield return Snap("91-decorations");
            yield return Tap("rdlow");Expect(BodyStage==0&&!fox.Crowned,"preserve independent valley form");yield return Tap("map");yield return new WaitForSecondsRealtime(1.22f);
            yield return Tap("layer2");yield return Tap("fieldPin1");yield return Tap("turnLeaf");
            yield return Tap("catalogRow3");yield return Tap("rdatlas");
            Expect(Area==16&&Course.code=="2.10"&&desk==Desk.Routes,"tree resolves 2.10 separately from 2.1");
        }
        IEnumerator ConsultBranches()
        {
            yield return Tap("rdstart");yield return Snap("01-routes");
            int liveCount=0;
            int[] origins={39*8+7,29*8+1,36*8+1,0*8+2,40*8+3,5*8+2};
            string[] questions={"二つの条件をどう整理するの？","別の仕事をしたらどうなるの？","同じ動きでも意味が違うの？","石の数とすき間が合わないのはなぜ？","平行な線はどこへ続くの？","草を食べる動物が減ったら？"};
            for(int k=0;k<origins.Length;k++)
            {
                int n=origins[k],f=n/8,group=canopy.fields[f].group;
                yield return Tap("rdGroup"+group);yield return Tap("rdField"+f);yield return Tap("rdHeight"+(n%8));
                yield return Tap("rdread");yield return Tap("rdask0");yield return Tap("rdpick"+((Current.key+1)%4));
                yield return Tap("rdspirit");Expect(page==Page.Tutor&&leafTutor&&selectedQuestion==n*3,"spirit linked "+n);
                yield return Tap("type");
                if(editing)foreach(char c in questions[k])CommitChar(c);
                else draft=questions[k];
                yield return Tap("submit");
                float timeout=Time.realtimeSinceStartup+ReplyLimit+3;
                while(waiting&&Time.realtimeSinceStartup<timeout)yield return null;
                Expect(!waiting&&(replyType=="live"||replyType=="saved")&&logbook.GuidedOnce(n*3),"reply settled "+n);
                if(replyType=="live")
                {
                    liveCount++;
                    Expect(SafeClue(Current,Topic,leafReply)&&leafReply!=Current.hint,"independent local prompt");
                }
                Debug.Log("WT synthetic "+Current.id+" mode="+replyType+" latencyMs="+latency+" / "+leafReply);
                yield return Snap("1"+k+"-"+replyType);
                yield return Tap("saved");
                Expect(replyType=="saved"&&leafReply==Current.hint,"ready-made hint separate");
                if(k==0)yield return Snap("20-saved");
                yield return Tap("spiritRetry");
                Expect(page==Page.Courses&&desk==Desk.Duel&&!leafTutor&&!waiting&&draft=="","close and retry");
                yield return Tap("rdpick"+Current.key);yield return Tap("rdread");yield return Tap("rdroutes");
            }
            Debug.Log("WT leaf AI accepted "+liveCount+" of "+origins.Length);
            Expect(liveCount>=1&&logbook.pending==0&&logbook.correct==origins.Length,"at least one accepted live and six corrections");
        }
        IEnumerator SevenStories()
        {
            yield return Tap("rdstart");yield return Snap("01-routes");
            yield return Tap("rdtales");
            for(int i=0;i<7;i++)
            {
                yield return Tap("taleList"+i);
                Expect(Scroll.Lights(logbook)==0&&Closures==i,"new letter "+i);
                for(int j=0;j<6;j++)
                {
                    int step=(i*6+j)%8;
                    yield return Tap("taleStep"+step);
                    if(j==0)yield return Snap("letter-"+i);
                    yield return Tap(j==0?"taleSite0":"taleNext");
                    Expect(Elevation==step&&Area==Scroll.fields[j]&&desk==Desk.Lesson,"chapter "+i+" "+j);
                    yield return Tap("rdask"+(j%3));
                    yield return Tap("rdpick"+Current.key);
                    Expect(logbook.correct==i*6+j+1,"story solved "+i+" "+j);
                    yield return Tap("rdtales");
                }
                yield return Tap("taleNext");yield return Tap("taleA");
                Expect(desk==Desk.Closing&&logbook.ends[i]==1,"first outcome "+i);
                yield return Snap("answer-"+i+"-a");
                yield return Tap("taleB");
                Expect(logbook.ends[i]==2&&Closures==i+1&&logbook.Valid(),"second outcome "+i);
                yield return Snap("answer-"+i+"-b");
                if(i%2==0)yield return Tap("taleA");
                yield return Tap("taleTurn");
            }
            Expect(desk==Desk.Night&&logbook.correct==42&&logbook.Marks==6,"seven letters completed");
            yield return Snap("89-festival");
            yield return Tap("rdroutes");yield return Tap("rdhistory");
            yield return Tap("rdsave");yield return Tap("rdconfirm");
            Expect(stored!=null&&stored.Valid()&&stored.ends[2]==1&&stored.ends[5]==2,"seven choices persisted");
        }
        IEnumerator InspectBook()
        {
            BookChecks.Routes();BookChecks.Content();
            yield return Tap("rdstart");yield return Snap("01-routes");
            int layouts=0,issues=0;
            void Inspect()
            {
                Draw();layouts++;
                issues+=ui.CheckText(chosen+" "+desk);
            }
            void Decide(string control)
            {
                if(ui.Hit(ui.Center(control))!=control)throw new Exception("Control "+control+" "+chosen+" "+desk);
                DeskAction(control);
            }
            for(int f=0;f<42;f++)
            {
                for(int h=0;h<8;h++)
                {
                    chosen=f*8+h;
                    DrawArrival();layouts++;issues+=ui.CheckText(chosen+" arrival");
                    Sheet(Desk.Routes);Inspect();
                    Decide("rdread");Inspect();
                    Decide("rdsource");Inspect();
                    Decide("back");Inspect();
                    for(int i=0;i<3;i++)
                    {
                        Decide("rdask"+i);Inspect();
                        Decide("rdterms");Inspect();Decide("back");Inspect();
                        Decide("rdaid");Inspect();
                        Decide("rdpick"+((Current.key+1)%4));Inspect();
                        Decide("rdwork");Inspect();
                        Decide("rdredo");Inspect();
                        Decide("rdpick"+Current.key);Inspect();
                        Decide("rdread");Inspect();
                    }
                    Decide("rdexam");Inspect();
                    for(int k=0;k<5;k++)
                    {
                        var ordinal=selectedQuestion;
                        Decide("rdterms");Inspect();Decide("rdreturn");Inspect();
                        if(!Paired||selectedQuestion!=ordinal||trialIndex!=k||desk!=Desk.Duel)
                            throw new Exception("exam premise "+ordinal);
                        Decide("rdpick"+Current.key);Inspect();
                    }
                    if(!logbook.Mastered(chosen))throw new Exception("matrix trial "+chosen);
                    yield return null;
                }
                Sheet(Desk.Routes);Inspect();Decide("rdexhibit");Inspect();
                for(int i=0;i<3;i++)for(int j=0;j<3;j++)
                {
                    Decide("labA"+i);Decide("labB"+j);Decide("labcheck");Inspect();
                }
                Debug.Log("WT matrix "+canopy.fields[f].code+" layouts="+layouts+" problems="+issues);
                yield return null;
            }
            Expect(logbook.correct==1008&&logbook.mastered==336&&logbook.pending==0&&logbook.AwardCount()==42,"all visible questions, exams and exhibits via desk actions");
            ShowErrors();Inspect();
            for(int k=0;k<reviews.Count;k++)
            {
                reviewIndex=k;Inspect();if(k%20==0)yield return null;
            }
            for(int i=0;i<7;i++)
            {
                chosen=Tale.All[i].fields[0]*8;
                OpenStory();Inspect();
                for(int h=0;h<8;h++){Decide("taleStep"+h);Inspect();}
                Decide("taleNext");Inspect();
                Decide("taleA");Inspect();Decide("taleB");Inspect();
            }
            Decide("taleTurn");Inspect();
            Expect(desk==Desk.Night&&logbook.Valid(),"full festival and story choices");
            Sheet(Desk.History);Inspect();
            yield return Snap("95-matrix");
            Debug.Log("WT matrix total "+layouts+" issues="+issues);
            Expect(issues==0,"minimum text fit and active buttons");
        }
    }
}
#endif
