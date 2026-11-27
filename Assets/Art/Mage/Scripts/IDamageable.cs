/// <summary>
/// Anything a fireball can hurt. Add ": IDamageable" to your player's health script and make sure it has
/// a public void TakeDamage(int amount) method (rename/adapt if yours is called something else).
/// </summary>
public interface IDamageable
{
    void TakeDamage(int amount);
}
