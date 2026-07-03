using UnityEngine;

public class NPCController : MonoBehaviour {
    public Transform player;          // Referensi ke Player (MC)
    public float chaseRange = 10f;    // Radius deteksi untuk mengejar
    public float attackRange = 1.5f;  // Radius serang
    public float speed = 5f;          // Kecepatan NPC

    private enum State { Idle, Patrol, Chase, Attack }
    private State currentState = State.Idle;

    public Transform[] patrolPoints;  // Titik waypoint untuk patroli
    private int patrolIndex = 0;

    void Update() {
        float distance = Vector3.Distance(transform.position, player.position);

        switch (currentState) {
            case State.Idle:
                // NPC diam dulu, lalu cek kondisi
                if (distance < chaseRange) currentState = State.Chase;
                else currentState = State.Patrol;
                break;

            case State.Patrol:
                Patrol();
                if (distance < chaseRange) currentState = State.Chase;
                break;

            case State.Chase:
                Chase();
                if (distance < attackRange) currentState = State.Attack;
                else if (distance > chaseRange) currentState = State.Patrol;
                break;

            case State.Attack:
                Attack();
                if (distance > attackRange) currentState = State.Chase;
                break;
        }
    }

    void Patrol() {
        if (patrolPoints.Length == 0) return;
        Transform target = patrolPoints[patrolIndex];
        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target.position) < 0.5f) {
            patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
        }
    }

    void Chase() {
        transform.position = Vector3.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
    }

    void Attack() {
        Debug.Log(gameObject.name + " menyerang Player!");
        PlayerHealth hp = player.GetComponent<PlayerHealth>();
        if (hp != null) hp.TakeDamage(10);
    }
}
