using UnityEngine;

public class Health
{
    public float health= 100f;
    public void damage(float damageamount)
    {
health-= damageamount;

if (health <= 0)
        {
            health=0;
        }
        

}

    public void heal(float healeamount)
    {
        
health+= healeamount;

    }


   public Health(float hel)
    {
        health=hel;

    }

    public float gethealth()
    {
        
        return health;
    }
}
