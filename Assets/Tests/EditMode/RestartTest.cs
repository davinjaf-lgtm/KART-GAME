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

        // Move and rotate the kart away from the start position.
        go.transform.position = new Vector3(5f, 2f, 0f);
        go.transform.rotation = Quaternion.Euler(0f, 0f, 45f);

        kart.ResetToStart();

        // Must be back at Tuning.StartPosition (full 3D); fails if ResetToStart does nothing.
        Assert.AreEqual(-0.87f, go.transform.position.x, 0.01f);
        Assert.AreEqual(-3.68f, go.transform.position.y, 0.01f);

        // Must be facing left: transform.up points to negative X.
        Assert.Less(go.transform.up.x, -0.9f);
    }
}
