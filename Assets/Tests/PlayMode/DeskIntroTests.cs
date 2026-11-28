using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class DeskIntroTests
{
    [UnityTest]
    public IEnumerator Intro_SkipUnlocksDeskAndComputerStartsOnlyOnce()
    {
        SceneManager.LoadScene("DeskIntro");
        yield return null;
        yield return null;
        var shot = Object.FindFirstObjectByType<DeskIntroShot>();
        Assert.That(shot, Is.Not.Null);
        Assert.That(Object.FindFirstObjectByType<DeskIntroSubtitles>(), Is.Not.Null);
        Assert.That(Object.FindFirstObjectByType<PhoneNotifications>(), Is.Not.Null);
        shot.Skip();
        yield return null;
        Assert.That(shot.Progress, Is.EqualTo(1));
        Assert.That(Object.FindFirstObjectByType<DeskInteraction>(), Is.Not.Null);
        var computer = Object.FindFirstObjectByType<DeskComputer>();
        Assert.That(computer.PoweredOn, Is.False);
        computer.PowerOn();
        computer.PowerOn();
        Assert.That(computer.PoweredOn, Is.True);
        var drawer = Object.FindFirstObjectByType<DeskDrawer>();
        Assert.That(drawer.IsOpen, Is.False);
        drawer.Toggle();
        Assert.That(drawer.IsMoving, Is.True);
        float timeout = Time.realtimeSinceStartup + 3;
        while (drawer.IsMoving && Time.realtimeSinceStartup < timeout) yield return null;
        Assert.That(drawer.IsOpen, Is.True);
        drawer.Toggle();
        while (drawer.IsMoving && Time.realtimeSinceStartup < timeout) yield return null;
        Assert.That(drawer.IsOpen, Is.False);
    }
}
