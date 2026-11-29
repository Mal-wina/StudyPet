import "./ModuleTask.css";
import { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import { createModuleTask, getDifficulties } from "./moduleTaskService";
import type { difficultyDto } from "../types/moduleTask";

function ModuleTaskCreate() {
    const { moduleId } = useParams();
    const navigate = useNavigate();

    const [question, setQuestion] = useState("");
    const [difficultyId, setDifficultyId] = useState(0);
    const [sortOrder, setSortOrder ] = useState(1);

    const [optionA, setOptionA] = useState("");
    const [optionB, setOptionB] = useState("");
    const [optionC, setOptionC] = useState("");
    const [optionD, setOptionD] = useState("");

    const [correctOption, setCorrectOption] = useState<"A" | "B" | "C" | "D">("A");

    const [explanation, setExplanation] = useState("");

    const [difficulties, setDifficulties] = useState<difficultyDto[]>([]);

    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        const loadDifficulties = async () => {
            try {
                const data = await getDifficulties();
                setDifficulties(data);

                if(data.length > 0) {
                    setDifficultyId(data[0].id);
                }
            } catch(error) {
                console.error(error);
                setError("Could not load difficulties.");
            }
        };

        loadDifficulties();
    }, []);

    const handleSubmit = async (
        e: React.FormEvent<HTMLFormElement> 
    ) => {
        e.preventDefault();

        if(!moduleId) return;

        if(!question.trim()) {
            setError("Question is required");
            return;
        }

        try {
            await createModuleTask({
                id: 0,
                moduleId: Number(moduleId),
                difficultyId: difficultyId,
                question: question,
                sortOrder: sortOrder,
                explanation: explanation || null,
                optionA: optionA, 
                optionB: optionB,
                optionC: optionC,
                optionD: optionD,
                correctOption: correctOption
            });

            navigate(`/modules/${moduleId}`);
        } catch(error) {
            console.error(error);
            setError( error instanceof Error ? error.message : "Could not create question.");
        }
    };

    return(
        <section className="admin-task-card">
            <h1> Add Question</h1>

            {error && (
                <p className="text-danger">{error}</p>
            )}

            <form onSubmit={handleSubmit}>

                <div className="form-group">
                    <label htmlFor="question">Question</label>
                    <textarea id="question" value={question} onChange={(e) => setQuestion(e.target.value)} />
                </div>

                <div className="form-group">
                    <label htmlFor="difficulty">Difficulty</label>
                    <select id="difficulty" value={difficultyId} onChange={(e) => setDifficultyId(Number(e.target.value))}>

                        {difficulties.map((difficulty) => (
                            <option key={difficulty.id} value={difficulty.id}>
                                {difficulty.difficultyLevel}
                            </option>
                        ))}
                        
                    </select>
                </div>

                <div className="form-group">
                    <label htmlFor="sortOrder">Question Number</label>
                    <input id="sortOrder" type="number" 
                            value={sortOrder} onChange={(e) => 
                                                setSortOrder(Number(e.target.value))   
                            } />
                </div>
                    
                {/* answer options for tasks */}

                <div className="form-group">
                    <label htmlFor="optionA">Option A</label>
                    <input id="optionA" value={optionA}
                            onChange={(e) => 
                                setOptionA(e.target.value)
                            } />
                </div>

                <div className="form-group">
                    <label htmlFor="optionB">Option B</label>
                    <input id="optionB" value={optionB}
                            onChange={(e) => 
                                setOptionB(e.target.value)
                            } />
                </div>

               <div className="form-group">
                    <label htmlFor="optionC">Option C</label>
                    <input id="optionC" value={optionC}
                            onChange={(e) => 
                                setOptionC(e.target.value)
                            } />
                </div>

                <div className="form-group">
                    <label htmlFor="optionD">Option D</label>
                    <input id="optionD" value={optionD}
                            onChange={(e) => 
                                setOptionD(e.target.value)
                            } />
                </div>

                {/* select correct answer */}

                <div className="form-group">
                    <label htmlFor="correctOption">Correct Answer</label>
                    <select id="correctOption"
                            value={correctOption}
                            onChange={(e) => 
                                setCorrectOption(e.target.value as "A" | "B" | "C" | "D" )
                            } >

                        <option value="A">A</option>
                        <option value="B">B</option>
                        <option value="C">C</option>
                        <option value="D">D</option>
                    </select>
                </div>

                <div className="form-group">
                    <label htmlFor="explanation">Explanation</label>
                    <textarea id="explanation"
                                value={explanation}
                                onChange={(e) => 
                                    setExplanation(e.target.value)
                                }/>
                </div>

                <button type="submit" className="all-buttons">
                    Add Question
                </button>

            </form>
        </section>
    );
}

export default ModuleTaskCreate;