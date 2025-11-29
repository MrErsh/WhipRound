using System;
using System.Collections;
using System.Reflection;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Markup;

namespace WhipRound.Converters
{
    //todo: tests
    public class EmptyEnumerableToObjectConverter : DependencyObject, IValueConverter
    {
        public static readonly DependencyProperty NotEmptyValueProperty =
            DependencyProperty.Register(nameof(NotEmptyValue), typeof(object), typeof(EmptyEnumerableToObjectConverter), new PropertyMetadata(null));

        public static readonly DependencyProperty EmptyValueProperty =
            DependencyProperty.Register(nameof(EmptyValue), typeof(object), typeof(EmptyEnumerableToObjectConverter), new PropertyMetadata(null));

        public object NotEmptyValue
        {
            get { return GetValue(NotEmptyValueProperty); }
            set { SetValue(NotEmptyValueProperty, value); }
        }

        public object EmptyValue
        {
            get { return GetValue(EmptyValueProperty); }
            set { SetValue(EmptyValueProperty, value); }
        }

        public object Convert(object value, Type targetType, object parameter, string language)
        {
            var isEmpty = CheckValueIsEmpty(value);

            if (TryParseBool(parameter))
            {
                isEmpty = !isEmpty;
            }

            return Convert(isEmpty ? EmptyValue : NotEmptyValue, targetType);
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }

        protected virtual bool CheckValueIsEmpty(object value)
        {
            bool isEmpty = true;
            var collection = value as IEnumerable;
            if (collection != null)
            {
                var enumerator = collection.GetEnumerator();
                isEmpty = !enumerator.MoveNext();
            }

            return isEmpty;
        }

        private bool TryParseBool(object value)
        {
            var parsed = false;
            if (value != null)
            {
                bool.TryParse(value.ToString(), out parsed);
            }

            return parsed;
        }

        private static object Convert(object value, Type targetType)
        {
            return targetType.IsInstanceOfType(value) 
                ? value 
                : XamlBindingHelper.ConvertValue(targetType, value);
        }
    }
}