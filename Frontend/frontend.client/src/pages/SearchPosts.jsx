import { postAPI } from "../api/postAPI";
import { likeAPI } from "../api/likeAPI";
import { useEffect, useState, useRef } from "react";
import { useLocation } from "react-router-dom";
import PostCard from "@/components/post/PostCard";
import "./SearchPosts.css";

export default function PeoplePage() {
    const location = useLocation();
    const query = location.state?.searchQuery || '';

    const [posts, setPosts] = useState([]);
    const [page, setPage] = useState(1);
    const [hasMore, setHasMore] = useState(true);
    const [isLoading, setIsLoading] = useState(false);
    const [error, setError] = useState(null);
    const pageSize = 12;

    const sentinelRef = useRef(null);

    const handleLikeToggle = async (postId, currentIsLiked) => {
        setPosts(prevPosts => prevPosts.map(post => {
            if (post.id === postId) {
                return {
                    ...post,
                    isLiked: !currentIsLiked,
                    likes: currentIsLiked ? post.likes - 1 : post.likes + 1
                };
            }
            return post;
        }));

        try {
            if (!currentIsLiked) {
                await likeAPI.create(1, postId);
            } else {
                await likeAPI.delete(1, postId);
            }
        } catch {
            setPosts(prevPosts => prevPosts.map(post => {
                if (post.id === postId) {
                    return {
                        ...post,
                        isLiked: currentIsLiked,
                        likes: currentIsLiked ? post.likes + 1 : post.likes - 1
                    };
                }
                return post;
            }));
        }
    };

    const handlePostDelete = async (postId) => {
        const previousPosts = posts;

        setPosts(prevPosts => prevPosts.filter(post => post.id !== postId));

        try {
            await postAPI.delete(postId);
        } catch {
            setPosts(previousPosts);
            alert("Ошибка удаления поста, попробуйте позже.")
        }
    }

    useEffect(() => {
        let cancelled = false;

        async function load() {
            setIsLoading(true);
            setError(null);

            try {
                const data = await postAPI.searchPosts(query, page, pageSize);
                if (cancelled) return;

                setPosts(prev => page === 1 ? data.posts : [...prev, ...data.posts]);
                setHasMore(data.posts.length === pageSize);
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
        <div className="container feed-container">
            <ul className="feed">
                {posts.map(post => (
                    <li key={post.id} className="feed-item">
                        <PostCard post={post} onLikeToggle={handleLikeToggle} onPostDelete={handlePostDelete}/>
                    </li>
                ))}
            </ul>

            <div ref={sentinelRef} className="feed-sentinel" />

            {isLoading && <div className="feed-loading">Загрузка...</div>}
            {error && <div className="feed-error">Ошибка: {error}</div>}
            {!hasMore && posts.length > 0 && (
                <div className="feed-end">Постов больше нет</div>
            )}
        </div>
    );
}