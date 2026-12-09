using System;
using UnityEngine;

namespace Project.Gameplay.Bumper
{
    /*
     * OK alors c'est un peu drole de faire ça
     * Tant qu'a faire des settings fait des Data
     * prcq l'assemblie Core c'est en gros tous ce qui est hors gameplay (c'est plus simple dans ce sens)
     * du coup les Datas vont dans Core, la Logique et le Runtime dans Gameplay
     */
    
    /*
     * a passer en scriptable object, en plus tu aura plus besoin du Serializable
     * mon chef comment ça tu me fait des public sans { get; private set; } (prochaine fois 1v1 octogone)
     */
    [Serializable]
    public class BumperLogicSettings
    {
        [Header("Propulsion")]
        public float impulseForce = 8f;
        public bool pushAwayFromCenter = true;
        public Vector2 customDirection = Vector2.up;
        public bool resetVelocityBeforePush = false;

        [Header("Filter")]
        [SerializeField]
        // il doit y avoir une struct ou un enum pour
        // directement chosir parmis les tags du projet
        // a la place d'ecrire en dure
        public string ballTag = "Ball";
        
        [Header("Score")]
        public int winScore = 10;
    }
    
    /*
     * separe ce genre de script ça les caches de la vue dans les dossiers c'est dommage
     * c'est bien globalement la logique a avoir juste pour la nomenclature normalement c'est
     * Data : XXXData ; Logique : XXX ; Runtime : XXXRuntime
     * 
     * OK alors du coup tu a tous les morceaux mais dans le mauvaise ordre
     * la c'est ton runitme qui creer la Data, ça doit etre l'inverse
     * au debut de la partie tu creer "X" Bumper, et pour chaque Bumper tu creer un Runtime qui s'associe
     * par associer c'est juste tu met un event dans la logique est le Runtime s'abbone (c'est dure a mettre en place en sah)
     * Dans notre cas malheureusement notre jeu est très Runtime mais pour le WinPoint ce serait
     * Runtime => Collision => le dit a la Logique => la Logique transmet l'info
     * mais typiquement c'est pour ça que je prefere passer par des SphereCast ect, ça garde la collision en logique
     * et on pourrait faire que dans une boucle on appelle une methode Logique qui cast dans la forme du Bumper
     * S'il y a une collision alors on reagit et sinon c'est ok on fait rien
     * Mon package pour boucler sans objet Mono il me sert a contourner ça, je peux faire la boucle direct en Logique
     * ça permettrait de faire des simu du jeu sans objet visuel et
     * que les billes rentrent quand meme en collision juste avec la position
     * (on fera pas ça je vois pas comment recreer les formes des bumper avec des Cast)
     */
    public class BumperLogic
    {
        public readonly BumperLogicSettings BumperSettings;
        public BumperLogic (BumperLogicSettings bumperSettings) => BumperSettings = bumperSettings;
        
        //passe plutot les données que t'as besoin plutot que le RB lui même
        //(worldCenterOfMass & linearVelocity)
        //Renomme peut etre par "Repulse" prcq "Push" c'est une methode de Unity qui fait autre chose
        public void TryPush(Rigidbody2D ball,Transform self) 
        {
            if (ball == null) return;
            if (!string.IsNullOrEmpty(BumperSettings.ballTag) && !ball.CompareTag(BumperSettings.ballTag)) return;

            //tu passe pas par des PhysicsMaterial du coup ?
            Vector2 dir = BumperSettings.pushAwayFromCenter
                ? (ball.worldCenterOfMass - (Vector2)self.position).normalized
                : BumperSettings.customDirection.normalized;

            if (dir.sqrMagnitude < 0.0001f)
                dir = Vector2.up;

            if (BumperSettings.resetVelocityBeforePush)
                ball.linearVelocity = Vector2.zero;

            //tu fais le addForce dans le coté runtime du coup
            //la Logique on va faire en sorte qu'elle calcul tout
            //et le runtime applique sur ses composants
            ball.AddForce(dir * BumperSettings.impulseForce, ForceMode2D.Impulse);
        }

        public int WinPoint(int currentScore)
        {
            return currentScore+= BumperSettings.winScore;
        }
    }
}
