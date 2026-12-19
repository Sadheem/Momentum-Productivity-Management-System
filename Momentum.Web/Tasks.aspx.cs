using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Momentum.BLL;
using Momentum.DAL;

namespace Momentum.Web
{
    public class TasksPage : MomentumPage
    {
        private readonly Services svc=new Services();protected Label Message;protected TextBox TitleInput,DueInput,DescriptionInput;protected DropDownList PriorityInput;protected Repeater TaskList;protected Panel NoTasks;
        private int UserId=>Convert.ToInt32(Session["UserId"]);
        protected void Page_Load(object sender,EventArgs e){if(Session["UserId"]==null){Response.Redirect("Login.aspx",true);return;}if(!IsPostBack)BindTasks();}
        private void BindTasks(){var t=svc.Tasks(UserId);TaskList.DataSource=t;TaskList.DataBind();NoTasks.Visible=t.Rows.Count==0;}
        protected void AddTask_Click(object sender,EventArgs e){try{DateTime due;DateTime? date=DateTime.TryParse(DueInput.Text,CultureInfo.InvariantCulture,DateTimeStyles.None,out due)?(DateTime?)due: null;svc.AddTask(UserId,TitleInput.Text,DescriptionInput.Text,PriorityInput.SelectedValue,date);TitleInput.Text=DescriptionInput.Text=DueInput.Text="";BindTasks();Message.CssClass="alert alert-success d-block";Message.Text="Task added.";}catch(Exception ex){Message.CssClass="alert alert-danger d-block";Message.Text=Server.HtmlEncode(SafeUi.MessageFor(ex));}}
        protected void TaskCommand(object sender,RepeaterCommandEventArgs e){try{int id=Convert.ToInt32(e.CommandArgument);if(e.CommandName=="done")svc.SetTaskStatus(UserId,id,"completed");if(e.CommandName=="reopen")svc.SetTaskStatus(UserId,id,"pending");if(e.CommandName=="delete")svc.DeleteTask(UserId,id);BindTasks();}catch{Message.CssClass="alert alert-danger d-block";Message.Text="Task update failed. Please try again.";}}
    }
}
