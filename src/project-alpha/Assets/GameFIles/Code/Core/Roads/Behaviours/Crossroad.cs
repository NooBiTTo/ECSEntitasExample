using Core.Pathfinding.Pathfinding;
using Dreamteck.Splines;
using UnityEngine;

namespace Core.Roads.Behaviours
{
    public class Crossroad : MonoBehaviour, IGraphNode
    {
        [SerializeField] protected Node m_node;
        [field: SerializeField] private string m_id;
        public Node Node {get => m_node;
            set => m_node = value;}

        public string Id
        {
            get => m_id;
            set => m_id = value;
        }

        public Vector3 Position
        {
            get => transform.position;
            set => transform.position = value;
        }
        
        private void OnDrawGizmos()
        {
            GUIStyle style = new GUIStyle();
            style.normal.textColor = Color.cyan;
            style.fontSize = 15;
            UnityEditor.Handles.Label(transform.position, $"{gameObject.name}", style);
        }
    }
}