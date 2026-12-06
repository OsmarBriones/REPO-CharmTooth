namespace CharmTooth
{
	/// <summary>
	/// The head the bomb thrower detaches and sends after the players: a bouncing ball that explodes after a few seconds. Hearty Bite may eat it
	/// while it is on its way (spawning or active), which cancels the explosion.
	/// </summary>
	internal static class BombHeads
	{
		/// <summary>The thrower's head when the held object is one that has not exploded yet, otherwise null.</summary>
		internal static EnemyBombThrowerHead? EdibleHead(PhysGrabObject held)
		{
			EnemyBombThrowerHead? head = held.GetComponent<EnemyBombThrowerHead>();
			if (head == null)
			{
				return null;
			}

			return head.currentState == EnemyBombThrowerHead.State.Spawn || head.currentState == EnemyBombThrowerHead.State.Active ? head : null;
		}
	}
}
