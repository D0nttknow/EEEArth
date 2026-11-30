using System.Collections.Generic;
using UnityEngine;

namespace Solution
{
    public class ZombieParade : OOPEnemy
    {
        private readonly LinkedList<GameObject> Parade = new LinkedList<GameObject>();
        public int SizeParade = 3;
        public int growEveryTurns = 4;
        public GameObject[] bodyPrefab;

        private int stepsSinceGrow = 0;

        public override void SetUP()
        {
            base.SetUP();
            positionX = (int)transform.position.x;
            positionY = (int)transform.position.y;
            Parade.AddFirst(gameObject);
        }

        public override void RandomMove()
        {
            List<GameObject> parts = ActiveParts();
            if (parts.Count == 0) return;

            Identity head = parts[0].GetComponent<Identity>();

            bool found = false;
            int toX = 0, toY = 0;
            Vector3 dir = Vector3.up;
            for (int i = 0; i < 10 && !found; i++)
            {
                dir = RandomizeDirection();
                toX = head.positionX + (int)dir.x;
                toY = head.positionY + (int)dir.y;
                found = !HasPlacement(toX, toY);
            }
            if (!found) return;

            int n = parts.Count;
            Vector2Int[] old = new Vector2Int[n];
            for (int i = 0; i < n; i++)
            {
                Identity id = parts[i].GetComponent<Identity>();
                old[i] = new Vector2Int(id.positionX, id.positionY);
            }

            mapGenerator.MoveIdentityTo(head, toX, toY);
            SpriteRenderer sr = parts[0].GetComponent<SpriteRenderer>();
            if (sr != null) sr.flipX = dir == Vector3.right;

            for (int i = 1; i < n; i++)
                mapGenerator.MoveIdentityTo(parts[i].GetComponent<Identity>(), old[i - 1].x, old[i - 1].y);

            if (n < SizeParade)
            {
                stepsSinceGrow++;
                if (stepsSinceGrow >= growEveryTurns)
                {
                    Grow(old[n - 1].x, old[n - 1].y);
                    stepsSinceGrow = 0;
                }
            }
        }

        private List<GameObject> ActiveParts()
        {
            List<GameObject> list = new List<GameObject>();
            LinkedListNode<GameObject> node = Parade.First;
            while (node != null)
            {
                LinkedListNode<GameObject> next = node.Next;
                if (node.Value == null) Parade.Remove(node);
                else if (node.Value.activeInHierarchy) list.Add(node.Value);
                node = next;
            }
            return list;
        }

        private Vector3 RandomizeDirection()
        {
            Vector3[] dirs = { Vector3.up, Vector3.down, Vector3.left, Vector3.right };
            return dirs[Random.Range(0, dirs.Length)];
        }

        private void Grow(int x, int y)
        {
            if (bodyPrefab == null || bodyPrefab.Length == 0) return;

            GameObject newPart = Instantiate(bodyPrefab[0], new Vector3(x, y, 0), Quaternion.identity);
            mapGenerator.TrackSpawned(newPart);
            Identity id = mapGenerator.SetUpItem(x, y, newPart, mapGenerator.enemyParent, OOPMapGenerator.EnemyTag);
            if (id == null) return;

            OOPEnemy en = id as OOPEnemy;
            if (en != null) en.isFollower = true;
            Parade.AddLast(newPart);
        }
    }
}