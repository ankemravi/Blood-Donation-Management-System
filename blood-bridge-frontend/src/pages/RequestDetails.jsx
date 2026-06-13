import { useEffect, useState } from "react";
import { useParams, useNavigate } from "react-router-dom";
import API from "../api/axios";
import toast from "react-hot-toast";
import { Building2, Phone, User, ArrowLeft } from "lucide-react";

export default function RequestDetails() {
  const { requestId } = useParams();
  const navigate = useNavigate();
  const [request, setRequest] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    API.get(`/bloodrequest/${requestId}`)
      .then(({ data }) => setRequest(data))
      .catch(() => toast.error("Request not found"))
      .finally(() => setLoading(false));
  }, [requestId]);

  if (loading) return <p style={{ padding: 40, textAlign: "center" }}>Loading...</p>;
  if (!request) return <p style={{ padding: 40, textAlign: "center" }}>Not found</p>;

  return (
    <div className="container" style={{ padding: "40px 20px", maxWidth: 600 }}>
      <button className="btn btn-outline btn-sm"
        style={{ marginBottom: 20, display: "flex", alignItems: "center", gap: 6 }}
        onClick={() => navigate(-1)}>
        <ArrowLeft size={14} /> Back
      </button>

      <div className="card">
        <div style={{ display: "flex", justifyContent: "space-between", alignItems: "center", marginBottom: 24 }}>
          <div style={{
            background: "var(--primary)", color: "white",
            borderRadius: 12, padding: "8px 20px",
            fontWeight: 800, fontSize: 22
          }}>
            {request.bloodGroupNeeded}
          </div>
          <span className={`badge badge-${request.status.toLowerCase()}`}>
            {request.status}
          </span>
        </div>

        <div style={{ display: "flex", flexDirection: "column", gap: 14 }}>
          <InfoRow icon={<User size={16} />} label="Requester" value={request.requesterName} />
          <InfoRow icon={<Phone size={16} />} label="Phone" value={request.requesterPhone} />
          {request.hospitalName && (
            <InfoRow icon={<Building2 size={16} />} label="Hospital" value={request.hospitalName} />
          )}
          <InfoRow label="Units Required" value={`${request.unitsRequired} unit(s)`} />
          <InfoRow label="Created At" value={new Date(request.createdAt).toLocaleString()} />
          {request.description && (
            <InfoRow label="Description" value={request.description} />
          )}

          {request.primaryDonorName && (
            <div style={{
              background: "var(--badge-accepted)",
              borderRadius: 12, padding: 16, marginTop: 8
            }}>
              <div style={{ fontWeight: 700, color: "var(--badge-accepted-text)", marginBottom: 8 }}>
                ✅ Primary Donor
              </div>
              <InfoRow label="Name" value={request.primaryDonorName} />
              <InfoRow label="Phone" value={request.primaryDonorPhone} />
            </div>
          )}
        </div>
      </div>
    </div>
  );
}

function InfoRow({ icon, label, value }) {
  return (
    <div style={{ display: "flex", alignItems: "flex-start", gap: 10 }}>
      {icon && <span style={{ color: "var(--text2)", marginTop: 2 }}>{icon}</span>}
      <div>
        <div style={{ fontSize: 12, color: "var(--text2)", fontWeight: 600 }}>{label}</div>
        <div style={{ fontSize: 14, fontWeight: 500, marginTop: 2 }}>{value}</div>
      </div>
    </div>
  );
}