// This file is for REACT JSX code only.

const e = React.createElement;

function ActivityFeed() {
    const [activities, setActivities] = React.useState([]);
    const [isLoading, setIsLoading] = React.useState(true);

    React.useEffect(() => {
        // Fetch the data from our C# API
        fetch('/api/activity')
            .then(res => res.json())
            .then(data => {
                setActivities(data);
                setIsLoading(false);
            })
            .catch(error => {
                console.error('Error fetching activity:', error);
                setIsLoading(false);
            });
    }, []); // The empty array means this runs only once when the component loads

    return (
        <div className="sidebar-section">
            <h3>Recent Activity</h3>
            {isLoading ? (
                <p style={{ fontSize: '0.9em', opacity: 0.7 }}>Loading activity...</p>
            ) : activities.length > 0 ? (
                <ul className="activity-list">
                    {activities.map((activity, index) => (
                        <li key={index}><span>{activity}</span></li>
                    ))}
                </ul>
            ) : (
                <p style={{ fontSize: '0.9em', opacity: 0.7 }}>No recent activity.</p>
            )}
        </div>
    );
}

// Find the placeholder div in our HTML
const activityContainer = document.querySelector('#react-activity-feed');
if (activityContainer) {
    // Create a React root and render our component
    const root = ReactDOM.createRoot(activityContainer);
    root.render(e(ActivityFeed));
}