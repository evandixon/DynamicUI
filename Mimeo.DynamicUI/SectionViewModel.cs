namespace Mimeo.DynamicUI
{
    public abstract class SectionViewModel : ViewModel
    {
        /// <summary>
        /// Gets a form field to display in the header of this section or tab.
        /// If non-null, takes precedence over <see cref="GetHeaderName"/>.
        /// </summary>
        public virtual FormFieldDefinition? HeaderFormField => null;

        /// <summary>
        /// Gets a name or localization key to display in the header of this section or tab
        /// when <see cref="GetHeaderFormField"/> returns null.
        /// </summary>
        public virtual string? HeaderName => null;
    }
}
