import './Module.css'

function ModuleDetails(){

return(
<section className="module-details">

    <div className="module-header">
        <p className="module-number"> Module @Model.Id</p>
        <h1> @Model.Name</h1>

    {/*@if (User.IsInRole("Admin"))
    {
        <div className="admin-options">
            <a asp-controller="Module"
                asp-action="Edit"
                asp-route-id="@Model.Id"
                className="all-buttons">
                Edit Module</a>

                <a asp-controller="Module"
                asp-action="Create"
                className="all-buttons">
                Add Module</a>

                <form asp-controller="Module"
                asp-action="DeleteConfirmed"
                asp-route-id="@Model.Id"
                method="post"
                onsubmit="return confirm('Are you sure you want to delete @Model.Name?')">
                <button type="submit" className="all-buttons delete-button">
                    Delete Module
                </button>
                </form>
        </div>
    } */}
    </div>

    {/* section with questions in each module */}
    
    <div className="task-section">
        <div className="task-title">
             <p>This module has no tasks yet.</p>
        </div>
        {/*
            @if (User.IsInRole("Admin"))
            {
                <a asp-controller="ModuleTask"
                asp-action="Create"
                asp-route-moduleId="@Model.Id"
                className="all-buttons">
                + Add Question</a>
            }
            </div>

            @if (Model.AllTasks.Count == 0)
    {
        <p>This module has no tasks yet.</p>
    }
    else
    {   
        <form asp-controller="ModuleTask"
                asp-action="SubmitAnswer"
                method="post">

                <input type="hidden"
                        name="moduleId"
                        value="@Model.Id" />

                @if (TempData["SubmitMessage"] != null)
                {
                    <p className="answer-feedback">@TempData["SubmitMessage"]</p>
                }
                  
            <div className="task-list">

                @{
                    string[] letters = { "A", "B", "C", "D"};
                }

                @foreach (var task in Model.AllTasks.OrderBy(t => t.SortOrder))
                {
                    int optionIndex = 0;
                    
                    <div className="task-card">
                    <h3>Question @task.SortOrder</h3>

                    <p className="task-question">@task.Question</p>
                    
                    <div className="task-options">
                        @foreach(var option in task.Options)
                            {
                                <label className="task-option">

                                    <input type="radio"
                                            name="answers[@task.Id]"
                                            value="@option.Id" />

                                    <span className="option-letter">
                                        @letters[optionIndex].
                                    </span>
                                    @option.Text
                                </label>
                                optionIndex++;
                            }
                        </div>

                        @if(TempData[$"AnswerFeedback_{task.Id}"] != null)
                                {
                                    <p className="answer-feedback">
                                        @TempData[$"AnswerFeedback_{task.Id}"]
                                    </p>
                                }

                    @if (User.IsInRole("Admin"))
                    {   
                                <div className="task-card-buttons">

                                <a asp-controller="ModuleTask"
                                asp-action="Edit"
                                asp-route-id="@task.Id"
                                className="task-button">
                                Edit</a>

                                <a asp-controller="ModuleTask"
                                    asp-action="Delete"
                                    asp-route-id="@task.Id"
                                    className="task-button task-delete-button">
                                    Delete</a>
                                    
                                </div>
                            }
                    </div>
                }
                </div>

                @if(!User.IsInRole("Admin"))
                {
                <div className="submit-quiz">
                    <button type="submit"
                            className="all-buttons">
                            Submit answers
                            </button>
                </div>
            }
            </form>
            }
            */}
        </div>
</section>

    )
};

export default ModuleDetails;