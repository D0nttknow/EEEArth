using UnityEngine;


namespace Solution
{
    public class Character : Identity
    {
        [Header("Character")]
        public int energy;
        public int maxEnergy;
        public int AttackPoint;

        protected bool isAlive;
        protected bool isFreeze;

        public SpriteRenderer spriteRenderer;

        [Header("color energy")]
        public Color normalColor = Color.white;
        public Color damagedColor1 = Color.yellow;
        public Color damagedColor2 = Color.red;

        public override void SetUP()
        {
            isAlive = true;
            isFreeze = false;
            Debug.Log("SetUP " + Name);
            spriteRenderer = GetComponent<SpriteRenderer>();
            energy = maxEnergy;

            UpdateSpriteColorBasedOnHealth();
        }
        protected void GetRemainEnergy()
        {
            Debug.Log(name + " : " + energy);
        }

        public virtual void Move(Vector2 direction)
        {
            if (isFreeze == true)
            {
                GetComponent<SpriteRenderer>().color = Color.white;
                isFreeze = false;
                return;
            }
            int toX = (int)(positionX + direction.x);
            int toY = (int)(positionY + direction.y);

            if (HasPlacement(toX, toY))
            {
                bool isCanWalkTo = mapGenerator.GetMapData(toX,toY).Hit();
                if (isCanWalkTo)
                {
                    UpdatePosition(toX, toY);
                }

            }
            else
            {
                UpdatePosition(toX, toY);
                TakeDamage(1);
            }

        }
        public override MapData Data { get { return MapData.Character; } }
        public virtual void UpdatePosition(int toX, int toY)
        {
            mapGenerator.MoveIdentityTo(this, toX, toY);
        }

        public bool HasPlacement(int x, int y)
        {
            var mapData = mapGenerator.GetMapData(x, y);
            return mapData != null;
        }
      

        public virtual void TakeDamage(int Damage)
        {
            energy -= Damage;
            Debug.Log(name + " Current Energy : " + energy);
            UpdateSpriteColorBasedOnHealth();
            CheckDead();
        }
        public virtual void TakeDamage(int Damage, bool freeze)
        {
            energy -= Damage;
            isFreeze = freeze;
            GetComponent<SpriteRenderer>().color = Color.blue;
            Debug.Log(name + " Current Energy : " + energy);
            Debug.Log("you is Freeze");
            UpdateSpriteColorBasedOnHealth();
            CheckDead();
        }


        public void Heal(int healPoint)
        {
            Heal(healPoint, false);
        }

        public void Heal(int healPoint, bool Bonuse)
        {
            energy += healPoint * (Bonuse ? 2 : 1);
            if (energy > maxEnergy)
            {
                energy = maxEnergy;
            }
            Debug.Log("Current Energy : " + energy);
        }

        public virtual void SetEnergy(int value)
        {
            energy = value;
            UpdateSpriteColorBasedOnHealth();
        }

        protected virtual void CheckDead()
        {
            if (energy <= 0) Despawn();
        }
        private void UpdateSpriteColorBasedOnHealth()
        {
            if (spriteRenderer == null) return;

            float healthPercentage = (float)energy / maxEnergy;

            if (healthPercentage > 0.66f)
            {
                spriteRenderer.color = normalColor;
            }
            else if (healthPercentage > 0.33f)
            {
                spriteRenderer.color = damagedColor1;
            }
            else
            {
                spriteRenderer.color = damagedColor2;
            }
            Debug.Log(name + " Health Percentage: " + (healthPercentage * 100) + "%");
        }

    }
}