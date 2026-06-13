import { useEffect, useState } from "react";
import API from "../api/axios";
import toast from "react-hot-toast";
import { MapPin, Droplets, Building2, Users } from "lucide-react";

export default function AvailableRequests() {
  const [requests, setRequests] = useState([]);
  const [loading, setLoading] = useState(true);
  const [accepting, setAccepting] = useState(null);

  const fetchRequests = async () => {
    try {
      const { data } = await API.get("/bloodrequest/available");
      setRequests(data);
    } catch {
      toast.error("Failed to load available requests");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { fetchRequests(); }, []);

  const handleAccept = async (requestId) => {
    setAccepting(requestId);
    try {
      await API.post(`/bloodrequest/accept/${requestId}`);
      toast.success("Request accepted! Roles assigned based on distance.");
      fetchRequests();
    } catch (err) {
      toast.error(err.response?.data?.message || "Could not accept request");
    } finally {
      setAccepting(null);
    }
  };

  if (loading) return <LoadingState />;

  return (
    <div className="container" style={{ padding: "40px 20px" }}>
      <h1 className="page-title">💉 Available Requests Near You</h1>

      {/* Info banner */}
      <div style={{
        background: "var(--bg3)",
        border: "1px solid var(--border)",
        borderRadius: 12,
        padding: "12px 16px",
        marginBottom: 24,
        fontSize: 13,
        color: "var(--text2)",
        display: "flex",
        alignItems: "center",
        gap: 8
      }}>
        <Users size={16} />
        You can accept both Pending and Accepted requests.
        If you are closer than the current primary donor,
        you will automatically become the primary donor.
      </div>

      {requests.length === 0 ? (
        <div className="empty-state">
          <Droplets size={48} />
          <p style={{ fontSize: 16, fontWeight: 600 }}>
            No requests near you right now
          </p>
          <p style={{ fontSize: 13, marginTop: 6 }}>
            Check back later or update your location
          </p>
        </div>
      ) : (
        <div className="grid">
          {requests.map((req) => (
            <div key={req.requestId} className="card"
              style={{
                borderTop: `4px solid ${req.status === "Accepted"
                  ? "#43a047" : "var(--primary)"}`
              }}>

              {/* Top row */}
              <div style={{
                display: "flex",
                justifyContent: "space-between",
                alignItems: "flex-start",
                marginBottom: 16
              }}>
                <div style={{
                  background: "var(--primary)",
                  color: "white",
                  borderRadius: 12,
                  padding: "8px 16px",
                  fontWeight: 800,
                  fontSize: 18
                }}>
                  {req.bloodGroupNeeded}
                </div>
                <span className={`badge badge-${req.status.toLowerCase()}`}>
                  {req.status}
                </span>
              </div>

              {/* Already accepted notice */}
              {req.status === "Accepted" && (
                <div style={{
                  background: "var(--badge-accepted)",
                  color: "var(--badge-accepted-text)",
                  borderRadius: 8,
                  padding: "8px 12px",
                  fontSize: 12,
                  fontWeight: 600,
                  marginBottom: 12
                }}>
                  ⚡ A donor already accepted — if you are closer,
                  you will become the primary donor!
                </div>
              )}

              {/* Info rows */}
              <div style={{
                display: "flex",
                flexDirection: "column",
                gap: 8,
                marginBottom: 16
              }}>
                {req.hospitalName && (
                  <div style={{
                    display: "flex", alignItems: "center",
                    gap: 8, fontSize: 14, color: "var(--text2)"
                  }}>
                    <Building2 size={14} /> {req.hospitalName}
                  </div>
                )}
                <div style={{
                  display: "flex", alignItems: "center",
                  gap: 8, fontSize: 14, color: "var(--text2)"
                }}>
                  <MapPin size={14} />
                  {req.city} — {req.distanceKm} km away
                </div>
              </div>

              {/* Bottom row */}
              <div style={{
                display: "flex",
                justifyContent: "space-between",
                alignItems: "center"
              }}>
                <span style={{ fontSize: 13, color: "var(--text2)" }}>
                  Units needed:{" "}
                  <strong style={{ color: "var(--text)" }}>
                    {req.unitsRequired}
                  </strong>
                </span>
                <button
                  className="btn btn-primary btn-sm"
                  onClick={() => handleAccept(req.requestId)}
                  disabled={accepting === req.requestId}
                >
                  {accepting === req.requestId ? "Accepting..." : "Accept"}
                </button>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}

function LoadingState() {
  return (
    <div className="container" style={{ padding: "40px 20px" }}>
      <div style={{
        display: "grid",
        gridTemplateColumns: "repeat(auto-fill, minmax(300px, 1fr))",
        gap: 20
      }}>
        {[1, 2, 3].map(i => (
          <div key={i} className="card" style={{
            height: 180,
            background: "var(--bg3)"
          }} />
        ))}
      </div>
    </div>
  );
}