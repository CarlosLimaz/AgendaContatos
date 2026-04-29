using AgendaContactosPartilhada.Models;

namespace AgendaContactosPartilhada.Services
{
    public class ContactAccessService
    {
        public bool PodeVer(User user, Contact contact)
        {
            if (user.Role?.Nome == "Administrador")
                return true;

            if (contact.CreatedByUserId == user.Id)
                return true;

            if (contact.TipoClassificacao == "Profissional" &&
                contact.IsShared &&
                contact.GroupId != null &&
                user.GroupId == contact.GroupId)
                return true;

            return false;
        }

        public bool PodeEditar(User user, Contact contact)
        {
            if (user.Role?.Nome == "Administrador")
                return true;

            if (contact.CreatedByUserId == user.Id)
                return true;

            if (user.Role?.Nome == "Gestor" &&
                contact.TipoClassificacao == "Profissional" &&
                contact.GroupId != null &&
                user.GroupId == contact.GroupId)
                return true;

            return false;
        }

        public bool PodeEliminar(User user, Contact contact)
        {
            if (user.Role?.Nome == "Administrador")
                return true;

            if (contact.CreatedByUserId == user.Id)
                return true;

            return false;
        }
    }
}