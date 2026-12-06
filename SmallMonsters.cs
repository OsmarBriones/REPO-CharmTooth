namespace CharmTooth
{
	/// <summary>Which monsters Hearty Bite may eat: the ones the game itself classes as the two lightest sizes.</summary>
	internal static class SmallMonsters
	{
		/// <summary>The monster's health component when the held object is a living small monster, otherwise null.</summary>
		internal static EnemyHealth? HealthOf(PhysGrabObject held)
		{
			EnemyRigidbody? body = held.GetComponent<EnemyRigidbody>();
			Enemy? enemy = body != null ? body.enemy : null;
			if (enemy == null || !enemy.HasHealth || enemy.Health == null || enemy.Health.dead)
			{
				return null;
			}

			return enemy.Type == EnemyType.VeryLight || enemy.Type == EnemyType.Light ? enemy.Health : null;
		}

		internal static bool IsEdible(PhysGrabObject held)
		{
			return HealthOf(held) != null;
		}
	}
}
