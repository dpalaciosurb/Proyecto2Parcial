using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Logica.Library
{
    public class TextBoxEvent
    {
        public void textKeyPress(KeyPressEventArgs e)
        {
            // bloquea el Enter para lo demás, solo permite letras, borrar o espacios.
            e.Handled = e.KeyChar == (char)Keys.Enter ||
            !(char.IsLetter(e.KeyChar) || 
            char.IsControl(e.KeyChar) || 
            char.IsSeparator(e.KeyChar));
        }

        public bool comprobarFormatoEmail(string email)
        {
            return new EmailAddressAttribute().IsValid(email);
        }

        public bool comprobarFormatoCadena(string cadena)
        {
            return new RegularExpressionAttribute(@"^[a-zA-Z]+$").IsValid(cadena);
        }
    }
}

//descartado

/*
         public void numberKeyPress(KeyPressEventArgs e)
        {
           
            if (char.IsLetter(e.KeyChar)) { e.Handled = false; }
            
            else if (e.KeyChar == Convert.ToChar(Keys.Enter)) { e.Handled = true; }
            
            else if (char.IsLetter(e.KeyChar)) { e.Handled = true; }
            
            else if (char.IsControl(e.KeyChar)) { e.Handled = false; }
            
            else if (char.IsSeparator(e.KeyChar)) { e.Handled = false; }
            else { e.Handled = true; }
        }
         */