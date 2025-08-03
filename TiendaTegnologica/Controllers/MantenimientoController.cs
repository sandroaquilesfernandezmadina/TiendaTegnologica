using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Microsoft.Ajax.Utilities;
using Newtonsoft.Json;
using TiendaTegnologica.Models;

namespace TiendaTegnologica.Controllers
{
    public class MantenimientoController : Controller
    {
        IEnumerable<Producto> productos() 
        {
            List<Producto> temporal = new List<Producto>();
            using (SqlConnection cn = new SqlConnection(ConfigurationManager.ConnectionStrings["cadena"].ConnectionString))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("usp_productos", cn);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read()) 
                {
                    temporal.Add(new Producto
                    {
                        idProducto = dr.GetInt32(0),
                        nombre = dr.GetString(1),
                        descripcion = dr.GetString(2),
                        precio =  dr.GetDecimal(3),
                        stock = dr.GetInt32(4),
                        nombreCategoria = dr.GetString(5),
                    });
                    
                }
                dr.Close();
                cn.Close();
            }
            return temporal;
        }
        IEnumerable<Categoria> categorias()
        {
            List<Categoria> temporal = new List<Categoria>();
            using (SqlConnection cn = new SqlConnection(ConfigurationManager.ConnectionStrings["cadena"].ConnectionString))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("usp_categorias", cn);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    temporal.Add(new Categoria
                    {
                     idCategoria = dr.GetInt32(0),
                     nombre = dr.GetString(1)
                    });

                }
                dr.Close();
                cn.Close();
            }
            return temporal;
        }
        IEnumerable<Producto> productosPorCategoria(int idCategoria)
        {
            List<Producto> temporal = new List<Producto>();
            using (SqlConnection cn = new SqlConnection(ConfigurationManager.ConnectionStrings["cadena"].ConnectionString))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("usp_obtener_categoria_productos", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idcategoria", idCategoria);

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    temporal.Add(new Producto
                    {
                        idProducto = dr.GetInt32(0),
                        nombre = dr.GetString(1),
                        descripcion = dr.GetString(2),
                        precio = dr.GetDecimal(3),
                        stock = dr.GetInt32(4),
                        idCategoria = dr.GetInt32(5),
                        nombreCategoria = dr.GetString(6)
                    });
                }
                dr.Close();
                cn.Close();
            }
            return temporal;
        }
        string agregar (Producto producto)
        {
            string mensaje = "";
            using (SqlConnection cn = new SqlConnection(ConfigurationManager.ConnectionStrings["cadena"].ConnectionString))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("usp_inserta_productos", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@nombre", producto.nombre);
                cmd.Parameters.AddWithValue("@descripcion", producto.descripcion);
                cmd.Parameters.AddWithValue("@precio", producto.precio);
                cmd.Parameters.AddWithValue("@stock", producto.stock);
                cmd.Parameters.AddWithValue("@idCategoria", producto.idCategoria);
                int i = cmd.ExecuteNonQuery();
                mensaje = "Se ha registrado " + i + " productos";
                cn.Close();
            }
            return mensaje;
     }
        string actualizar(Producto producto)
        {
            string mensaje = "";
            using (SqlConnection cn = new SqlConnection(ConfigurationManager.ConnectionStrings["cadena"].ConnectionString))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("usp_editar_productos", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idProducto", producto.idProducto);
                cmd.Parameters.AddWithValue("@nombre", producto.nombre);
                cmd.Parameters.AddWithValue("@descripcion", producto.descripcion);
                cmd.Parameters.AddWithValue("@precio", producto.precio);
                cmd.Parameters.AddWithValue("@stock", producto.stock);
                cmd.Parameters.AddWithValue("@idCategoria", producto.idCategoria);
                int i = cmd.ExecuteNonQuery();
                mensaje = "Se ha sctualizado " + i + " productos";
                cn.Close();
            }
            return mensaje;
        }
        public string eliminar(int id)
        {
            string mensaje = "";
            string cadena = ConfigurationManager.ConnectionStrings["cadena"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(cadena))
            {
                SqlCommand cmd = new SqlCommand("usp_eliminar_producto", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idProducto", id);

                cn.Open();
                int filas = cmd.ExecuteNonQuery();
                mensaje = $"Se eliminó {filas} producto(s)";
            }

            return mensaje;
        }
        public Producto buscar(int id)
        {
            Producto prod = null;

            string cadena = ConfigurationManager.ConnectionStrings["cadena"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(cadena))
            {
                SqlCommand cmd = new SqlCommand("usp_consulta_id_productos", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idProducto", id);

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    prod = new Producto
                    {
                        idProducto = id, // asumimos que no lo retorna el SP, pero lo tienes
                        nombre = dr["nombre"].ToString(),
                        descripcion = dr["descripcion"].ToString(),
                        precio = Convert.ToDecimal(dr["precio"]),
                        stock = Convert.ToInt32(dr["stock"]),
                        idCategoria = Convert.ToInt32(dr["idCategoria"]),
                        nombreCategoria = dr["nombreCategoria"].ToString()
                    };
                }
                dr.Close();
            }
            return prod;
        }


        // GET: Mantenimiento
        public ActionResult Index( int? idCategoria = null, int page = 1, int pageSize = 9)
        {

            List<Producto> productos = this.productos().ToList(); // Lista completa

            if (idCategoria != null)
            {
                productos = productosPorCategoria(idCategoria.Value).ToList(); // Usa SP

                var categoria = categorias().FirstOrDefault(c => c.idCategoria == idCategoria.Value);
                if(categoria != null)
                {
                    ViewBag.NombreCategoria = categoria.nombre;
                }
            }
            else
            {
                productos = this.productos().ToList(); // Usa todos los productos
            }

            int totalProductos = productos.Count;

            // Lógica de paginación
            var productosPaginados = productos
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();



            ViewBag.TotalPaginas = (int)Math.Ceiling((double)totalProductos / pageSize);
            ViewBag.PaginaActual = page;
            ViewBag.Categorias = new SelectList(categorias(), "idCategoria", "nombre");
            ViewBag.idCategoriaSeleccionada = idCategoria;

            return View(productosPaginados);
        }


        [HttpGet]
        public ActionResult Crear()
        {
            ViewBag.categorias = new SelectList(categorias(), "idCategoria", "nombre");
            return View(new Producto());
        }

        [HttpPost]
        public ActionResult Crear(Producto reg)
        {
            ViewBag.mensaje = agregar(reg);
            ViewBag.categorias = new SelectList(categorias(), "idCategoria", "nombre", reg.idCategoria);
            return View(reg);
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            Producto reg = buscar(id);
            ViewBag.categorias = new SelectList(categorias(), "idCategoria", "nombre" ,reg.idCategoria);
            return View(reg);
        }

        [HttpPost]
        public ActionResult Edit(Producto reg)
        {
            ViewBag.mensaje = actualizar(reg);
            ViewBag.categorias = new SelectList(categorias(), "idCategoria", "nombre", reg.idCategoria);
            return View(reg);
        }

        [HttpGet]
        public ActionResult Details(int id)
        {
            Producto reg = buscar(id); 
            return View(reg);
        }

        public ActionResult delete(int id)
        {
            string mensaje = eliminar(id);
            TempData["mensaje"] = mensaje; // Para mostrar mensaje si quieres en Index
            return RedirectToAction("Index"); // Redirige a la lista de productos
        }

        [HttpGet]
        public ActionResult select(int? id = null )
        {
            if (id == null)
                return RedirectToAction("Index");
            Producto reg = buscar(id.Value);
            ViewBag.Categorias = new SelectList(categorias(), "idCategoria", "nombre");
            return View(reg);
        }

        [HttpPost]
        public ActionResult select(int codigo, int cantidad)
        {
            Producto reg = buscar(codigo);

            ViewBag.Categorias = new SelectList(categorias(), "idCategoria", "nombre");

            List<Registro> auxiliar;
            if (Session["carrito"] != null)
            {
                auxiliar = JsonConvert.DeserializeObject<List<Registro>>((string)Session["carrito"]);
            }
            else
            {
                auxiliar = new List<Registro>();
            }

            Registro item = auxiliar.FirstOrDefault(p => p.idProducto == codigo);

            if (item != null)
            {
                item.cantidad += cantidad;
            }
            else
            {
                item = new Registro()
                {
                    idProducto = reg.idProducto,
                    nombre = reg.nombre,
                    descripcion = reg.descripcion,
                    precio = reg.precio,
                    nombreCategoria = reg.nombreCategoria,
                    cantidad = cantidad
                };
                auxiliar.Add(item);
            }

            // Guardar carrito en la sesión
            Session["carrito"] = JsonConvert.SerializeObject(auxiliar);

            // Aquí REDIRECCIONAS al carrito
            return RedirectToAction("Carrito");
        }

        public ActionResult Carrito()
        {
            //no se aperturó el carrito
            if (Session["carrito"] == null)
            {
                return RedirectToAction("Index");
            }
            //si se aperturó pero no hay registros
            List<Registro> auxiliar = JsonConvert.DeserializeObject<List<Registro>>((string)Session["carrito"]);
            if (auxiliar.Count == 0)
            {
                return RedirectToAction("Index");
            }
            //si tienes registros
            return View(auxiliar);
        }

        public ActionResult EliminarString(int id)
        {
            //recupro el contenido del Session
            List<Registro> auxiliar = JsonConvert.DeserializeObject<List<Registro>>((string)Session["carrito"]);
            //buscar el registro por codigo y eliminar
            Registro item = auxiliar.FirstOrDefault(s => s.idProducto == id);
            auxiliar.Remove(item);
            //volver a almacenar auxiliar en Session carrito
            Session["carrito"] = JsonConvert.SerializeObject(auxiliar);
            return RedirectToAction("Carrito");
        }

        [HttpGet]
        public ActionResult Pedido()
        {
            //recuperar los registros del Session carrito
            List<Registro> auxiliar = JsonConvert.DeserializeObject<List<Registro>>((string)Session["carrito"]);
            //si no hay registros redireccionar al Index
            if (auxiliar.Count == 0) return RedirectToAction("Index");
            //si tienes registros
            ViewBag.carrito = auxiliar;
            return View(new Pedido());
        }

        [HttpPost]

        public ActionResult Pedido(Pedido reg)
        {
            string mensaje = "";
            using (SqlConnection cn = new SqlConnection(ConfigurationManager.ConnectionStrings["cadena"].ConnectionString))
            {
                cn.Open();
                SqlTransaction tr = cn.BeginTransaction(IsolationLevel.Serializable);
                try
                {
                    IEnumerable<Registro> auxiliar = JsonConvert.DeserializeObject<List<Registro>>((string)Session["carrito"]);
                    SqlCommand cmd = new SqlCommand("usp_pedido_add", cn, tr);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@npedido", SqlDbType.VarChar, 8).Direction = ParameterDirection.Output;
                    cmd.Parameters.AddWithValue("@dnicliente", reg.dnicliente);
                    cmd.Parameters.AddWithValue("@nomcliente", reg.nomcliente);
                    cmd.Parameters.AddWithValue("@emailcliente", reg.emailcliente);
                    cmd.Parameters.AddWithValue("@fonocliente", reg.fonocliente);
                    cmd.ExecuteNonQuery();
                    string idpedido = cmd.Parameters["@npedido"].Value.ToString();
                    auxiliar.ForEach(item =>
                    {
                        cmd = new SqlCommand("usp_pedido_detalle_add @npedido, @idproducto, @precio, @cantidad", cn, tr);
                        cmd.Parameters.AddWithValue("@npedido", idpedido);
                        cmd.Parameters.AddWithValue("@idproducto", item.idProducto);
                        cmd.Parameters.AddWithValue("@precio", item.precio);
                        cmd.Parameters.AddWithValue("@cantidad", item.cantidad);
                        cmd.ExecuteNonQuery();
                    });
                    tr.Commit(); //si todo está Ok
                    mensaje = $"Se ha registrado el pedido número {idpedido} satisfactoriamente";
                }
                catch (Exception ex)
                {
                    mensaje = ex.Message;
                    tr.Rollback(); //deshacer el proceso en caso de error
                }
                finally
                {
                    cn.Close();
                }
            }
            return RedirectToAction("Mensaje", new { msj = mensaje });
        }

        public ActionResult Mensaje(string msj)
        {
            ViewBag.mensaje = msj;
            Session.Abandon(); //cancelamos la session
            return View();

        }
    }
}