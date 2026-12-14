using Autodesk.Revit.DB;

namespace Revit.Sugar;

/// <summary>
/// Extension members for <see cref="Autodesk.Revit.DB.Category"/> that hide version differences in
/// category access.
/// </summary>
public static class CategoryExtensions
{
    extension(Category category)
    {
        /// <summary>
        /// Determines whether this category is the given built-in category, independent of the Revit
        /// version's underlying category API.
        /// </summary>
        /// <param name="builtInCategory">The built-in category to compare against.</param>
        /// <returns><see langword="true"/> if this category matches <paramref name="builtInCategory"/>; otherwise <see langword="false"/>.</returns>
        public bool IsBuiltInCategory(BuiltInCategory builtInCategory)
        {
#if !AFTER2024
            return category.Id.IsCategory(builtInCategory);
#else
            return category.BuiltInCategory == builtInCategory;
#endif
        }

#if !AFTER2023
        /// <summary>
        /// Gets the <see cref="Autodesk.Revit.DB.BuiltInCategory"/> corresponding to this
        /// category's <see cref="Autodesk.Revit.DB.Category.Id"/>.
        /// </summary>
        public BuiltInCategory BuiltInCategory => (BuiltInCategory)category.Id.IntegerValue;
#endif
    }
}
