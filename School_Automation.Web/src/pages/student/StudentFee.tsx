import { useState, useEffect } from 'react';
import { CreditCard, DollarSign, Download, Clock } from 'lucide-react';
import jsPDF from 'jspdf';
import autoTable from 'jspdf-autotable';

const StudentFee = () => {
  const [data, setData] = useState({
    currentBalance: 0,
    records: [] as any[]
  });
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    const fetchFeeStatus = async () => {
      try {
        const token = localStorage.getItem('token');
        const response = await fetch('http://localhost:5159/api/fee/student-fee', {
          headers: {
            'Authorization': `Bearer ${token}`
          }
        });
        if (response.ok) {
          const result = await response.json();
          setData(result);
        }
      } catch (err) {
        console.error('Failed to fetch fee status', err);
      } finally {
        setIsLoading(false);
      }
    };
    fetchFeeStatus();
  }, []);

  const handleDownloadPDF = (fee: any) => {
    const doc = new jsPDF();
    
    // Add School Logo
    const img = new Image();
    img.src = '/logo.png';
    doc.addImage(img, 'PNG', 14, 10, 20, 20);
    
    // Header
    doc.setFontSize(22);
    doc.setTextColor(42, 35, 96);
    doc.text('QAS School System', 40, 20);
    
    doc.setFontSize(14);
    doc.setTextColor(100);
    doc.text('Fee Voucher', 40, 28);
    
    doc.setFontSize(10);
    doc.text('Receipt Number: ' + fee.receiptNo, 140, 20);
    doc.text('Date: ' + new Date().toLocaleDateString(), 140, 25);
    
    // Divider
    doc.setDrawColor(200);
    doc.line(14, 35, 196, 35);
    
    // Details
    doc.setFontSize(12);
    doc.setTextColor(50);
    doc.text('Fee Details', 14, 45);
    doc.setFontSize(10);
    doc.text('Fee Month: ' + fee.month + ' ' + fee.year, 14, 53);
    doc.text('Status: ' + fee.status, 14, 59);
    doc.text('Payment Date: ' + fee.paymentDate, 14, 65);
    
    // Table
    autoTable(doc, {
      startY: 75,
      head: [['Description', 'Amount']],
      body: [
        ['Monthly Tuition Fee', fee.amountPaid]
      ],
      foot: [['Total Paid', fee.amountPaid]],
      theme: 'grid',
      headStyles: { fillColor: [42, 35, 96] },
      footStyles: { fillColor: [240, 240, 240], textColor: [42, 35, 96] }
    });
    
    // Footer
    const finalY = (doc as any).lastAutoTable.finalY || 150;
    doc.setFontSize(10);
    doc.text('This is a computer-generated document. No signature is required.', 14, finalY + 20);
    
    doc.save(`Fee_Voucher_${fee.month}_${fee.year}.pdf`);
  };

  return (
    <div className="space-y-6 animate-[fade-in_0.4s_ease-out]">
      <div className="flex justify-between items-center bg-white p-6 rounded-2xl shadow-sm border border-brand-border/50">
        <div>
          <h2 className="text-2xl font-bold text-gray-900">Fee Status</h2>
          <p className="text-gray-500">Manage your tuition fees and download receipts</p>
        </div>
        <div className="bg-green-50 p-3 rounded-xl text-green-600">
          <CreditCard size={28} />
        </div>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <div className="lg:col-span-2 space-y-6">
          <div className="bg-white rounded-2xl shadow-sm border border-brand-border/50 overflow-hidden">
            <div className="p-6 border-b border-gray-100 bg-gray-50/50">
              <h3 className="font-bold text-gray-800 text-lg">Payment History</h3>
            </div>
            <div className="overflow-x-auto">
              <table className="w-full text-left border-collapse">
                <thead>
                  <tr className="bg-white text-gray-500 text-sm uppercase tracking-wider border-b border-gray-100">
                    <th className="px-6 py-4 font-medium">Month/Year</th>
                    <th className="px-6 py-4 font-medium">Amount</th>
                    <th className="px-6 py-4 font-medium">Date Paid</th>
                    <th className="px-6 py-4 font-medium">Status</th>
                    <th className="px-6 py-4 font-medium text-right">Receipt</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-gray-100">

                  {isLoading ? (
                    <tr>
                      <td colSpan={5} className="px-6 py-8 text-center text-gray-500">Loading fee records...</td>
                    </tr>
                  ) : data.records.length === 0 ? (
                    <tr>
                      <td colSpan={5} className="px-6 py-8 text-center text-gray-500">No payment history found.</td>
                    </tr>
                  ) : (
                    data.records.map((fee, idx) => (
                      <tr key={idx} className="hover:bg-gray-50 transition-colors">
                        <td className="px-6 py-4 font-medium text-gray-900">{fee.month} {fee.year}</td>
                        <td className="px-6 py-4 text-gray-600">Rs. {fee.amountPaid}</td>
                        <td className="px-6 py-4 text-gray-500">{fee.paymentDate}</td>
                        <td className="px-6 py-4">
                          <span className="inline-flex items-center px-2.5 py-1 rounded-full text-xs font-bold bg-green-100 text-green-800">
                            {fee.status}
                          </span>
                        </td>
                        <td className="px-6 py-4 text-right">
                          <button 
                            onClick={() => handleDownloadPDF(fee)}
                            className="text-gray-500 hover:text-brand-purple hover:bg-brand-lavender p-2 rounded-lg transition-colors inline-flex items-center"
                          >
                            <Download size={16} className="mr-1" /> PDF
                          </button>
                        </td>
                      </tr>
                    ))
                  )}
                </tbody>
              </table>
            </div>
          </div>
        </div>

        <div className="space-y-6">
          <div className="bg-gradient-to-br from-brand-purple to-[#2A2360] rounded-2xl p-6 text-white shadow-xl">
            <h3 className="font-medium text-brand-lavender mb-6">Current Balance</h3>
            {isLoading ? (
              <div className="h-12 w-24 bg-white/20 animate-pulse rounded mb-2"></div>
            ) : (
              <div className="flex items-baseline mb-2">
                <span className="text-5xl font-bold">Rs. {data.currentBalance}</span>
                <span className="ml-2 text-brand-lavender">.00</span>
              </div>
            )}
            
            <button className="w-full bg-white text-brand-purple font-bold py-3 px-4 rounded-xl hover:bg-gray-50 transition-colors shadow-md flex items-center justify-center">
              <DollarSign size={18} className="mr-2" /> Pay Online Now
            </button>
          </div>

          <div className="bg-white rounded-2xl p-6 shadow-sm border border-brand-border/50">
            <h3 className="font-bold text-gray-800 mb-4">Fee Breakdown</h3>
            <div className="space-y-3">
              <div className="flex justify-between text-sm">
                <span className="text-gray-500">Monthly Tuition Fee</span>
                <span className="font-medium text-gray-900">Rs. {isLoading ? '0' : data.currentBalance}.00</span>
              </div>
              <div className="pt-3 border-t border-gray-100 flex justify-between font-bold">
                <span className="text-gray-800">Total</span>
                <span className="text-brand-purple">Rs. {data.currentBalance}.00</span>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default StudentFee;
