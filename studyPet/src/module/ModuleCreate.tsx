import './Module.css'

function ModuleCreate(){
    return(

<section className="admin-module">
    <h1>Add Module</h1>

    <form asp-action="Create" method="post" className="admin-module-form">
        <div asp-validation-summary="ModelOnly" className="text-danger"></div>
        
        <div>
            <label asp-for="Name"></label>
            <input asp-for="Name" />

            <span asp-validation-for="Name"></span>
        </div>

        <div className="admin-buttons">
            <button type="submit" className="all-buttons">
                Create Module
            </button>

            <a asp-controller="Home" asp-action="Index" className="all-buttons">
                Cancel
            </a>
        </div>
    </form>
</section>

    )
};

export default ModuleCreate;