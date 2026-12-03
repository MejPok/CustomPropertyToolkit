namespace Attributes.Types
{
    /// <summary>
    /// This attribute is used to mark a FIELD for automatic property generation.
    /// Generates a property with the same name as the field, first letter capitalized without underscore. Automatically binds to INotifyPropertyChanged
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class AutoProperty : Attribute
    {

    }
}
