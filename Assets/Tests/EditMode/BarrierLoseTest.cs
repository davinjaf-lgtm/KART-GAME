using NUnit.Framework;
using UnityEngine;

public class BarrierLoseTest
{
    [Test]
    public void HittingBarrierTriggersLoseState()
    {
        var gmGo = new GameObject("GameManager");
        var gm = gmGo.AddComponent<GameManager>();
        GameManager.Instance = gm;

        var kartGo = new GameObject("Kart");
        kartGo.AddComponent<Rigidbody2D>();
        kartGo.AddComponent<CircleCollider2D>();
        var kart = kartGo.AddComponent<KartController>();

        kart.HandleBarrierHit();

        Assert.IsTrue(gm.IsGameOver);
        Assert.AreEqual("You lose", gm.Message);
    }
}
