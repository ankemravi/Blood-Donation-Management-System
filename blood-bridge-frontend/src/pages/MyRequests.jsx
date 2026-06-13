import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import API from "../api/axios";
import toast from "react-hot-toast";
import { Building2, Clock } from "lucide-react";

export default function MyRequests() {
  const [requests, setRequests] = useState([]);
  const [loading, setLoading] = useState(true);
  const navigate = useNavigate();

  const fetchRequests = async () => {
    try {
      const { data } = await API.get("/bloodrequest/my-requests");
      setRequests(data);
    } catch {
      toast.error("Failed to load requests");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { fetchRequests(); }, []);

  const handleComplete = async (requestId) => {
    try {
      await API.put(`/bloodrequest/complete/${requestId}`);
      toast.success("Request marked as completed!");
      fetchRequests();
    } catch (err) {
      toast.error(err.response?.data?.message || "Could not complete request");
    }
  };

  const handleCancel = async (requestId) => {
    try {
      await API.put(`/bloodrequest/cancel/${requestId}`);
      toast.success("Request cancelled");
      fetchRequests();
    } catch (err) {
      toast.error(err.response?.data?.message || "Could not cancel request");
    }
  };

  if (loading) return <p style={{ padding: 40, textAlign: "center" }}>Loading...</p>;

  return (
    <div className="container" style={{ padding: "40px 20px" }}>
      <h1 className="page-title">📋 My Blood Requests</h1>

      {requests.length === 0 ? (
        <div className="empty-state">
          <Clock size={48} />
          <p style={{ fontSize: 16, fontWeight: 600 }}>No requests yet</p>
          <button className="btn btn-primary" style={{ marginTop: 16 }}
            onClick={() => navigate("/create-request")}>
            Create Your First Request
          </button>
        </div>
      ) : (
        <div style={{ display: "flex", flexDirection: "column", gap: 16 }}>
          {requests.map((req) => (
            <div key={req.requestId} className="card">
              <div style={{ display: "flex", justifyContent: "space-between", alignItems: "center", flexWrap: "wrap", gap: 12 }}>
                <div style={{ display: "flex", alignItems: "center", gap: 16 }}>
                  <div style={{
                    background: "var(--primary)", color: "white",
                    borderRadius: 10, padding: "6px 14px",
                    fontWeight: 800, fontSize: 16
                  }}>
                    {req.bloodGroupNeeded}
                  </div>
                  <div>
                    <div style={{ display: "flex", alignItems: "center", gap: 6, fontSize: 14, color: "var(--text2)" }}>
                      <Building2 size={13} /> {req.hospitalName || "No hospital specified"}
                    </div>
                    <div style={{ fontSize: 12, color: "var(--text2)", marginTop: 4 }}>
                      {new Date(req.createdAt).toLocaleString()} • {req.unitsRequired} unit(s)
                    </div>
                    {req.primaryDonorName && (
                      <div style={{ fontSize: 13, color: "#43a047", marginTop: 4, fontWeight: 600 }}>
                        ✅ Primary Donor: {req.primaryDonorName}
                      </div>
                    )}
                  </div>
                </div>

                <div style={{ display: "flex", alignItems: "center", gap: 8 }}>
                  <span className={`badge badge-${req.status.toLowerCase()}`}>
                    {req.status}
                  </span>

                  {req.status === "Accepted" && (
                    <button className="btn btn-primary btn-sm"
                      onClick={() => handleComplete(req.requestId)}>
                      Mark Complete
                    </button>
                  )}

                  {req.status === "Pending" && (
                    <button className="btn btn-outline btn-sm"
                      style={{ borderColor: "#e53935", color: "#e53935" }}
                      onClick={() => handleCancel(req.requestId)}>
                      Cancel
                    </button>
                  )}

                  <button className="btn btn-outline btn-sm"
                    onClick={() => navigate(`/request/${req.requestId}`)}>
                    Details
                  </button>
                </div>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}