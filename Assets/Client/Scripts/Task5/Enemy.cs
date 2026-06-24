namespace Client.Scripts.Task5
{
    public class Enemy : GameplayEntity //Example of entity
    {
        public void Die()
        {
            SetGameplayActive(false);
        }
    }
}