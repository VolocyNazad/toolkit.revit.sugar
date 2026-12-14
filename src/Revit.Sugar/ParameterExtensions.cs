using Autodesk.Revit.DB;

namespace Revit.Sugar;

/// <summary>
/// Extension members for <see cref="Autodesk.Revit.DB.Parameter"/> that hide version differences in
/// parameter metadata.
/// </summary>
public static class ParameterExtensions
{
    extension(Parameter parameter)
    {
        /// <summary>
        /// Determines whether this parameter is a yes/no parameter, independent of the Revit version.
        /// </summary>
        /// <returns><see langword="true"/> when this parameter is a yes/no parameter; otherwise <see langword="false"/>.</returns>
        /// <remarks>
        /// Revit 2021 exposes the yes/no kind as <c>ParameterType</c>; Revit 2022 moved it to
        /// <c>SpecTypeId.Boolean.YesNo</c>.
        /// </remarks>
        public bool IsYesNo()
        {
#if AFTER2022
            return parameter.Definition.GetDataType().Equals(SpecTypeId.Boolean.YesNo);
#else
            return parameter.Definition.ParameterType == ParameterType.YesNo;
#endif
        }
    }
}
