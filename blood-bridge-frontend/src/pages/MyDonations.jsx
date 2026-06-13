import { useEffect, useState } from "react";
import API from "../api/axios";
import toast from "react-hot-toast";
import { Heart, Building2 } from "lucide-react";

export default function MyDonations() {
  const [donations, setDonations] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    API.get("/bloodrequest/my-donations")
      .then(({ data }) => setDonations(data))
      .catch(() => toast.error("Failed to load donations"))
      .finally(() => setLoading(false));
  }, []);

  if (loading) return <p style={{ padding: 40, textAlign: "center" }}>Loading...</p>;

  return (
    <div className="container" style={{ padding: "40px 20px" }}>
      <h1 className="page-title">❤️ My Donations</h1>

      {donations.length === 0 ? (
        <div className="empty-state">
          <Heart size={48} />
          <p style={{ fontSize: 16, fontWeight: 600 }}>No donations yet</p>
          <p style={{ fontSize: 13, marginTop: 6 }}>Accept a blood request to start donating</p>
        </div>
      ) : (
        <div style={{ display: "flex", flexDirection: "column", gap: 16 }}>
          {donations.map((d) => (
            <div key={d.requestId} className="card">
              <div style={{ display: "flex", justifyContent: "space-between", alignItems: "center", flexWrap: "wrap", gap: 12 }}>
                <div style={{ display: "flex", alignItems: "center", gap: 16 }}>
                  <div style={{
                    background: "#43a047", color: "white",
                    borderRadius: 10, padding: "6px 14px",
                    fontWeight: 800, fontSize: 16
                  }}>
                    {d.bloodGroupNeeded}
                  </div>
                  <div>
                    <div style={{ fontWeight: 600, fontSize: 15 }}>
                      For: {d.requesterName}
                    </div>
                    {d.hospitalName && (
                      <div style={{ display: "flex", alignItems: "center", gap: 6, fontSize: 13, color: "var(--text2)", marginTop: 4 }}>
                        <Building2 size={12} /> {d.hospitalName}
                      </div>
                    )}
                    <div style={{ fontSize: 12, color: "var(--text2)", marginTop: 4 }}>
                      Accepted: {new Date(d.acceptedAt).toLocaleString()}
                    </div>
                  </div>
                </div>
                <span className={`badge badge-${d.status.toLowerCase()}`}>
                  {d.status}
                </span>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}