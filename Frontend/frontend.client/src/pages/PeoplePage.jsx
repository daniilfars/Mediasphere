import { userAPI } from "../api/userAPI";
import { useEffect, useState, useRef } from "react";
import { useLocation } from "react-router-dom";
import UserCard from "@/components/user/UserCard";
import "./PeoplePage.css";

export default function PeoplePage() {
    const location = useLocation();
    const query = location.state?.searchQuery || '';

    const [users, setUsers] = useState([]);
    const [page, setPage] = useState(1);
    const [hasMore, setHasMore] = useState(true);
    const [isLoading, setIsLoading] = useState(false);
    const [error, setError] = useState(null);
    const pageSize = 12;

    const sentinelRef = useRef(null);

    useEffect(() => {
        let cancelled = false;

        async function load() {
            setIsLoading(true);
            setError(null);

            try {
                const data = await userAPI.searchUsers(query, page, pageSize);
                if (cancelled) return;

                setUsers(prev => page === 1 ? data.users : [...prev, ...data.users]);
                setHasMore(data.users.length === pageSize);
            } catch (err) {
                if (cancelled) return;
                setError(err.message || 'Ошибка загрузки');
            } finally {
                if (!cancelled) setIsLoading(false);
            }
        }

        load();
        return () => { cancelled = true; };
    }, [page]);

    useEffect(() => {
        const sentinel = sentinelRef.current;
        if (!sentinel || !hasMore || isLoading) return;

        const observer = new IntersectionObserver(
            (entries) => {
                if (entries[0].isIntersecting) {
                    setPage(p => p + 1);
                }
            },
            { rootMargin: '200px' }
        );

        observer.observe(sentinel);
        return () => observer.disconnect();
    }, [hasMore, isLoading]);

    return (
        <div className="container">
            <ul className="people-list">
                {users.map(user => (
                    <li key={user.id} className="people-item">
                        <UserCard user={user}/>
                    </li>
                ))}
            </ul>

            <div ref={sentinelRef} className="feed-sentinel" />

            {isLoading && <div className="follow-loading">Загрузка...</div>}
            {error && <div className="follow-error">Ошибка: {error}</div>}
        </div>
    );
}