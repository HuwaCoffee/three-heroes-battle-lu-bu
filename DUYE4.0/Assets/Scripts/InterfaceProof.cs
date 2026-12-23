using System.Collections;
using UnityEngine;
public partial class Ash
{
    void UIClick(float x,float y)
    {
        pendingClick=mode;clickPosition=new Vector2(x*sc,Screen.height-y*sc);cam.Render();
    }
    IEnumerator InterfaceCheck()
    {
        var wait=new WaitForEndOfFrame();
        Shot("home");UIClick(MenuX,MenuRow(2)+34);yield return wait;
        Require(practice&&role==0);Shot("trial");
        UIClick(TrialX+119,27+182+38+15);Require(Has("J01"));
        UIClick(TrialX+130,27+97);yield return wait;
        Require(practice&&role==1&&mob.Count==9);Shot("bow");
        UIClick(TrialX+210,27+97);yield return wait;
        Require(practice&&role==2&&mob.Count==7);Shot("hammer");
        UIClick(TrialX+42,27+97);yield return wait;
        Require(role==0&&Has("J01"));Shot("restored");
        UIClick(TrialX+52,27+576);Require(role==0&&!Has("J01"));
        UIClick(TrialX+203,27+25);Require(_trialFold);Shot("fold");
        UIClick(TrialX+203,27+25);UIClick(TrialX+190,27+576);yield return wait;Require(mode==Mode.Title);
        UIClick(MenuX,MenuRow(1)+34);yield return wait;Require(_inRoom);Shot("online");
        CoopLeave("",true);yield return wait;mode=Mode.Help;yield return wait;Shot("manual");
        Menu();yield return wait;UIClick(MenuX,MenuRow(0)+34);yield return wait;
        Require(mode==Mode.Roster);Shot("roster");Deploy();
        for(int i=0;i<50;i++)yield return wait;
        Shot("fight");Pause();Shot("pause");mode=Mode.Fight;Draft();Shot("growth");
        mode=Mode.Won;Shot("win");Debug.Log("COURT_UI_PASS "+!verificationFailed);
    }
}
