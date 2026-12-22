using System.Collections;

namespace FmtMauiBallistic.Selectors
{
    public class ZebraListTemplateSelector : DataTemplateSelector
    {
        public DataTemplate EvenTemplate { get; set; } = null!;
        public DataTemplate OddTemplate { get; set; } = null!;

        protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
        {
            if (container is CollectionView collectionView && collectionView.ItemsSource is IList list)
            {
                int index = list.IndexOf(item);
                return (index % 2 == 0) ? EvenTemplate : OddTemplate;
            }

            return EvenTemplate;
        }
    }
}
