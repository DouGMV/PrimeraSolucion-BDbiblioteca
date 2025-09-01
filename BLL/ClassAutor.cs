using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.DataSetAutorxsdTableAdapters;

namespace BLL
{
    public class ClassAutor
    {
        private AutorTableAdapter Autor = null;
        public ClassAutor()
        {
            Autor = new AutorTableAdapter();

        }//Fin Constructor

        public DataTable ListadoAutores() 
        {
            return Autor.GetData();//Get data Autor del inge

        }//Fin ListadoAutores


    }
}
