using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace One_dimensional_array
{
    public partial class CategoryUseArraySessionVariables : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLookup_Click(object sender, EventArgs e)
        {
            //Declare a new array.
            String[] strCategoryArray = new String[5];

            //Get the array from the session variable.
            strCategoryArray = Session["strCategoryArray"] as String[];

            int i32Index;

            if (int.TryParse(txtIndex.Text, out i32Index))
            {
                lblCategory.Text = strCategoryArray[i32Index];
            }
            else
            {
                lblCategory.Text = "Ingrese un número válido";
            }
        }
    }
}