import './Module.css'

function ModuleEdit(){
    return(

<section className="admin-module">
    <h1>Edit Module</h1>

    <form asp-action="Edit" method="post" className="admin-module-form">
        <div asp-validation-summary="ModelOnly" className="text-danger"></div>

        <input type="hidden" asp-for="Id" />
        
        <div>
            <label asp-for="Name"></label>
            <input asp-for="Name" />

            <span asp-validation-for="Name"></span>
        </div>

        <div className="admin-buttons">
            <button type="submit" className="all-buttons">
                Save Changes
            </button>

            <a asp-controller="Module" asp-action="Details" asp-route-id="@Model.Id" className="all-buttons">
                Cancel
            </a>
        </div>
    </form>
</section>



    )
};

export default ModuleEdit;