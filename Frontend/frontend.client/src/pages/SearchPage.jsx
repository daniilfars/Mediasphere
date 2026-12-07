import { userAPI } from "../api/userAPI";
import { useEffect, useState } from "react";
import { useLocation, Link } from "react-router-dom";
import UserCard from "@/components/user/UserCard";
import "./SearchPage.css";


export default function SearchPage() {
    const location = useLocation();
    const query = location.state?.searchQuery || '';

    const [users, setUsers] = useState([]);
    const [isLoading, setIsLoading] = useState(false);
    const [error, setError] = useState(null);
    const pageSize = 3;

    useEffect(() => {
        if (!query) return;

        async function load() {
            setIsLoading(true);
            setError(null);
            try {
                const data = await userAPI.searchUsers(query, 1, pageSize);
                setUsers(data.users)
            } catch {
                setError("Поиск временно не доступен");
            } finally {
                setIsLoading(false);
            }
        }

        load();
    }, [query])

    return (
        <div className="container search-container">
            <ul className="search-users-list">
                <div className="search-users-container">
                    <p>Люди</p>
                    <Link to="/people" state={ {searchQuery: query} }>Показать всех</Link>
                </div>

                {users.map(user => (
                    <li key={user.id} className="search-users-item">
                        <UserCard user={user}/>
                    </li>
                ))}
            </ul>

            {isLoading && <div className="follow-loading">Загрузка...</div>}
            {error && <div className="follow-error">Ошибка: {error}</div>}
            {!isLoading && !error && users.length === 0 && <div className="search-result-not-found">Результат не найден</div>}
        </div>
    )
}