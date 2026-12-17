using NUnit.Framework;
using UnityEngine;

public class RestartTest
{
    [Test]
    public void RestartPutsKartBackAtStartPosition()
    {
        var go = new GameObject("Kart");
        go.AddComponent<Rigidbody2D>();
        var kart = go.AddComponent<KartController>();

        // Move the kart away from the start position.
        go.transform.position = new Vector2(10f, 5f);

        kart.ResetToStart();

        // Must be back at (0,0); the test fails if ResetToStart does nothing.
        Assert.AreEqual(new Vector2(0f, 0f), go.transform.position);
    }
}
