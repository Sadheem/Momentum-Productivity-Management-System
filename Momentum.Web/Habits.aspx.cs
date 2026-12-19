using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Momentum.BLL;

namespace Momentum.Web
{
    public class HabitsPage : MomentumPage
    {
        private readonly Services svc=new Services();protected Label Message;protected TextBox NameInput,DescriptionInput;protected DropDownList FrequencyInput,TargetInput;protected Repeater HabitList;protected Panel NoHabits;private int UserId=>Convert.ToInt32(Session["UserId"]);
        protected void Page_Load(object sender,EventArgs e){if(Session["UserId"]==null){Response.Redirect("Login.aspx",true);return;}if(!IsPostBack)BindHabits();}
        private void BindHabits(){var h=svc.Habits(UserId);HabitList.DataSource=h;HabitList.DataBind();NoHabits.Visible=h.Rows.Count==0;}
        protected void AddHabit_Click(object sender,EventArgs e){try{svc.AddHabit(UserId,NameInput.Text,DescriptionInput.Text,FrequencyInput.SelectedValue,int.Parse(TargetInput.SelectedValue));NameInput.Text=DescriptionInput.Text="";BindHabits();Message.CssClass="alert alert-success d-block";Message.Text="Habit created.";}catch(Exception ex){Message.CssClass="alert alert-danger d-block";Message.Text=Server.HtmlEncode(SafeUi.MessageFor(ex));}}
        protected void HabitCommand(object sender,RepeaterCommandEventArgs e){if(e.CommandName!="complete")return;try{bool changed=svc.CompleteHabit(UserId,Convert.ToInt32(e.CommandArgument));BindHabits();Message.CssClass=changed?"alert alert-success d-block":"alert alert-info d-block";Message.Text=changed?"Habit checked in for today.":"Already completed today, or this habit is inactive.";}catch{Message.CssClass="alert alert-danger d-block";Message.Text="Could not save the habit check-in.";}}
    }
}
