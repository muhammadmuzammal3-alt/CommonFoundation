
namespace CF.Domain.Core.Interfaces
{
    /// <summary>
    /// The privilege provider interface.
    /// </summary>
    public interface IPrivilegeProvider
    {
        /// <summary>
        /// Have no privilege.
        /// </summary>
        /// <returns>A bool.</returns>
        bool HasNoPrivilege();

        /// <summary>
        /// Have admin privilege.
        /// </summary>
        /// <returns>A bool.</returns>
        bool HasAdminPrivilege();

        /// <summary>
        /// Have custom privilege.
        /// </summary>
        /// <returns>A bool.</returns>
        bool HasCustomPrivilege();

        /// <summary>
        /// Have admin or custom privilege.
        /// </summary>
        /// <returns>A bool.</returns>
        bool HasAdminOrCustomPrivilege();
    }
}
