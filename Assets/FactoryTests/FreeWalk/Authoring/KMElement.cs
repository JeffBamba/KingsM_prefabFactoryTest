using UnityEngine;
using Kings.Factory.Actors;
using Kings.B17;

namespace Kings.Factory.FreeWalk
{
    // All values live on the prefab, including the binding. Names and sibling order are free.
    [DisallowMultipleComponent]
    public sealed class KMElement : MonoBehaviour
    {
        public enum Kind { Surface, Actor, Light, Effect, Occluder, Floor, Action, Waypoint, Player, Projection }
        [HideInInspector] public Kind kind;
        [HideInInspector] public int[] slots;
        [HideInInspector] public Vector2 origin;
        [Min(0)] public float velocita=1,ritardo;
        [Min(0)] public float intensita=1;
        public Color colore=Color.white;
        public Material materiale;
        public Texture2D texture;
        [Min(.01f)] public float raggio=1;
        [HideInInspector] public float initialRadius=1;
        [HideInInspector] public int indiceLuce;
        public SourceKind sorgente;
        [Min(0)] public float potenza=1;
        [Min(.01f)] public float ampiezza=1;
        public ActionId azione;
        public A2Facing orientamento;
        public string etichetta;
        public Transform indicatore;
        public Vector2 areaClic;
        [Min(0)] public float secondo;
        public int ordine;
        public bool visibile=true;
        [HideInInspector] public string consiglio;
    }
}
