using System;
using UnityEngine;

namespace Project.Gameplay.Bumper
{
    public class BumperLogic
    {
        public readonly BumperData BumperSettings;
        public BumperLogic (BumperData bumperSettings) => BumperSettings = bumperSettings;
        
        //passe plutot les données que t'as besoin plutot que le RB lui même
        //(worldCenterOfMass & linearVelocity)
        public Vector2 Repulse(Rigidbody2D ball,Transform self) 
        {
            if (ball == null) return Vector2.zero;
            if (!string.IsNullOrEmpty(BumperSettings.ballTag) && !ball.CompareTag(BumperSettings.ballTag)) return  Vector2.zero;
            
            Vector2 dir = BumperSettings.pushAwayFromCenter
                ? (ball.worldCenterOfMass - (Vector2)self.position).normalized
                : BumperSettings.customDirection.normalized;

            if (dir.sqrMagnitude < 0.0001f)
                dir = Vector2.up;

            if (BumperSettings.resetVelocityBeforePush)
                ball.linearVelocity = Vector2.zero;
            return dir * BumperSettings.impulseForce;
        }

        public int WinPoint(int currentScore)
        {
            return currentScore+= BumperSettings.winScore;
        }
    }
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
