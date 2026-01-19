using UnityEngine;

namespace LazySloth.Grid
{
    public class WalkableAreaCellView : MonoBehaviour
    {
        [SerializeField] private CellView _cellView;
        [SerializeField] private GameObject _walkableRoot;
        [SerializeField] private GameObject _unwalkableRoot;
        
        private void OnEnable()
        {
            _cellView.Config.Subscribe(Setup, true);
        }

        private void OnDisable()
        {
            _cellView.Config.Unsubscribe(Setup);
        }

        private void Setup(ICellConfig config)
        {
            if (config == null) { return;}
            
            _walkableRoot.SetActive(IsCellWalkable(config));
            _unwalkableRoot.SetActive(!IsCellWalkable(config));
        }

        private bool IsCellWalkable(ICellConfig cellConfig) => cellConfig.Properties.HasProperty<WalkableCellProperty>();
    }
}