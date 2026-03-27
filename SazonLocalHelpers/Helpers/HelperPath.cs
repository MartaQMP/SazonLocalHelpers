using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;

namespace SazonLocalHelpers.Helpers
{
    public enum Folders { Images, Productos, Subcategorias, Usuarios }

    public class HelperPath
    {
        private IWebHostEnvironment webHostEnvironment;
        private IServer server;

        public HelperPath(IWebHostEnvironment webHostEnvironment, IServer server)
        {
            this.webHostEnvironment = webHostEnvironment;
            this.server = server;
        }

        public string MapPath(string fileName, Folders folder)
        {
            string carpeta = "";
            if (folder == Folders.Productos)
            {
                carpeta = Path.Combine("images", "productos");
            }
            else if (folder == Folders.Subcategorias)
            {
                carpeta = Path.Combine("images", "subcategorias");
            }
            else if (folder == Folders.Usuarios)
            {
                carpeta = Path.Combine("images", "usuarios");
            }
            else if(folder == Folders.Images)
            {
                carpeta = "images";
            }
            string rootPath = this.webHostEnvironment.WebRootPath;
            string path = Path.Combine(rootPath, carpeta, fileName);
            return path;
        }

        public string MapUrlPath(string fileName, Folders folder)
        {
            string carpeta = "";
            if (folder == Folders.Productos)
            {
                carpeta = "images/productos";
            }
            else if (folder == Folders.Subcategorias)
            {
                carpeta = "images/subcategorias";
            }
            else if (folder == Folders.Usuarios)
            {
                carpeta = "images/usuarios";
            }
            else if (folder == Folders.Images)
            {
                carpeta = "images";
            }
                var address = this.server.Features.Get<IServerAddressesFeature>().Addresses;
            string serverUrl = address.FirstOrDefault();
            return serverUrl + "/" + carpeta + "/" + fileName;
        }
    }
}
