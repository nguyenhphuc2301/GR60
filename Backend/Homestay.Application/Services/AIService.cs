using Homestay.Application.DTOS;
using Homestay.Application.DTOS.AIModel;
using Homestay.Application.DTOS.AIPrice;
using Homestay.Application.Interfaces;
using Homestay.Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Homestay.Application.Services
{
    public class AIService : IAIService
    {
        private HttpClient _httpClient;
        private IUnitOfWork _unitOfWork;
        private string _model;
        private readonly IConfiguration _configuration;
        public AIService(IUnitOfWork unitOfWork,IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            _model = _configuration["APIAI:model"] ?? throw new Exception();
        }

        public async Task<string> GetMessageAIResponse(NgayDuDoanRequest ngayDuDoanRequest, DataAIprice dataAIprice)
        {
         string _apiToken = _configuration["APIAI:apiToken"]?? throw new Exception();
         string _accountId = _configuration["APIAI:accountId"] ?? throw new Exception();

        _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiToken);
            string endpoint = $"https://api.cloudflare.com/client/v4/accounts/{_accountId}/ai/run/{_model}";


            //var price = dataAIprice.PriceList.Select(x => x.ToString());
            //var day = dataAIprice.PriceList.Select(x => x.ToString());
            var CheckGia = dataAIprice.PriceList != null ? string.Join(", ", dataAIprice.PriceList.Select(x => x.ToString()).Zip(dataAIprice.PriceList.Select(x => x.ToString()), (ngay, gia) => $"{ngay} có giá là: {gia}")) : null;
            string userPrompt =
                //@$"
                //                Bạn là AI dự đoán giá phòng homestay.
                //                Nhiệm vụ:
                //                Dựa vào dữ liệu được gửi, hãy dự đoán giá trong trong khoảng từ ngày bắt đầu dự đoán đến ngày kết thúc dự đoán:
                //                 + ngày bắt đầu dự đoán: {ngayDuDoanRequest.Ngay_Bat_Dau_Du_doan.ToString("dd/MM/yyyy")}
                //                 + ngày kết thúc dự đoán: {ngayDuDoanRequest.Ngay_Ket_Thuc_Du_doan.ToString("dd/MM/yyyy")}

                //                * Yêu cầu bắt buộc:
                //                - Chỉ trả về duy nhất một JSON hợp lệ
                //                - Không thêm bất kỳ text nào ngoài JSON
                //                - Không giải thích ngoài JSON
                //                - Không cần lời giải thích chỉ cần file Json với định dạng bênh dưới
                //                Format:
                //                {{
                //                  ""Gia_Du_Doan"": number,
                //                  ""Ly_Do"": string
                //                }}

                //                Quy tắc:
                //                - Giá dự đoán là số nguyên (VND)
                //                - Dao động trong khoảng ±5% đến ±15% so với giá hiện tại
                //                - Viết tự nhiên như con người (không máy móc)
                //                - Nêu rõ NGUYÊN NHÂN cụ thể (ví dụ: cuối tuần, thời tiết, lượng khách, xu hướng đặt phòng)
                //                - Có ít nhất 3 yếu tố ảnh hưởng
                //                - Không viết chung chung kiểu: ""do nhu cầu tăng""
                //                - Không dài quá 5 câu và không ngắn quá 2 câu
                //                - Tăng thêm số lượng lý do dự đoán 
                //                - Nếu tỷ lệ lấp đầy có chữ số thập phân thì chỉ lấy 3 chữ số thập phân thôi

                //                Dữ liệu,nếu dữ liệu nào không có thì hãy bỏ qua:
                //                 + Giá phòng dự đoán đã được duyệt của các lần trước dự đoán trước: {CheckGia}
                //                 + Loại phòng: {dataAIprice.Loai_Phong}
                //                 + Tỉ lệ lấp đầy trong 7 ngày:{dataAIprice.OccupancyRateLast7Days} %
                //                 + Sức chứa Số người lớn: {dataAIprice.So_Nguoi_Lon}
                //                 + Sức chứa Số trẻ em: {dataAIprice.So_Tre_Em}
                //                 + Giá Gốc của phòng:{dataAIprice.Gia_Goc}
                //                 + Hãy xem xét kỹ các yếu tố ảnh hưởng đến giá phòng trong khoảng thời gian dự đoán từ {ngayDuDoanRequest.Ngay_Bat_Dau_Du_doan.ToString("dd/MM/yyyy")} đến {ngayDuDoanRequest.Ngay_Ket_Thuc_Du_doan.ToString("dd/MM/yyyy")} như: 
                //                     Cuối tuần (thứ 6, thứ 7, chủ nhật);
                //                     Thời tiết (nắng, mưa, bão);
                //                     Ngày lễ (tết, noel, quốc khánh, giải phóng miền nam, quốc tế lao động) ở trong năm đó chỉ xét những ngày chưa đến, chênh lệch (1 -> 3 ngày) 
                //                 + Danh sách các lễ: 
                //                     Ngày Giải phóng miền Nam (ngày 30 tháng 4);
                //                     Ngày Quốc tế Lao động (ngày 1 tháng 5);
                //                     Quốc khánh Việt Nam (ngày 2 tháng 9);
                //                     Tết Dương lịch (ngày 1 tháng 1);
                //                     Tết Nguyên đán (từ ngày 15 tháng 1 đến ngày 30 tháng 2); 
                //                     Noel(từ ngày 23 tháng 12 đến ngày 25 tháng 12)
                //                 + Địa điểm: Đà nẵng
                //               * Chú ý:
                //                - Ngày lễ chỉ được xem xét nếu nó nằm trong khoảng thời gian dự đoán
                //                - trong response không có ```json\n
                //                Output MUST be valid JSON only. If not, fix it before returning.
                //                ";
                @$"
                    Bạn là một Chuyên gia định giá phòng (Revenue Manager) và hệ thống AI dự đoán giá homestay thông minh tại Đà Nẵng.
                    Nhiệm vụ của bạn là phân tích dữ liệu đầu vào và đưa ra mức giá tối ưu nhất, kèm theo lời giải thích sắc bén, tự nhiên như một con người đang tư vấn chiến lược.

                    [YÊU CẦU ĐẦU RA BẮT BUỘC - STRICT JSON]
                    1. CHỈ trả về một chuỗi JSON hợp lệ duy nhất.
                    2. KHÔNG thêm bất kỳ văn bản, lời chào, hay giải thích nào bên ngoài khối JSON.
                    3. KHÔNG bọc JSON trong markdown (ví dụ: không dùng ```json ... 
                    ```).
                    4. Định dạng chuẩn xác:
                    {{
                      ""Gia_Du_Doan"": number,
                      ""Ly_Do"": ""string""
                    }}

                    [QUY TẮC DỰ ĐOÁN GIÁ & VIẾT LÝ DO]
                    - Giá dự đoán (""Gia_Du_Doan""): Phải là số nguyên (VND), dao động từ ±5% đến ±15% so với Giá Gốc.
                    - Lý do dự đoán (""Ly_Do""): 
                      + Viết văn phong tự nhiên, chuyên nghiệp, mang tính tư vấn chiến lược (không giống máy móc liệt kê).
                      + Độ dài: Từ 3 đến 5 câu.
                      + Phải tổng hợp và liên kết mượt mà ÍT NHẤT 3 YẾU TỐ trong số sau: tỷ lệ lấp đầy, tính chất ngày (cuối tuần/lễ), sức chứa phòng, thời tiết Đà Nẵng, và xu hướng đặt phòng.
                      + Tuyệt đối KHÔNG dùng các câu chung chung như ""do nhu cầu tăng"". Hãy cụ thể (VD: ""Thời gian này rơi vào sát kỳ nghỉ lễ 30/4 cộng với tỷ lệ lấp đầy tuần qua đang ở mức cao..."").
                      + Nếu tỷ lệ lấp đầy có số thập phân, chỉ hiển thị tối đa 3 chữ số thập phân.

                    [DỮ LIỆU ĐẦU VÀO]
                    + Địa điểm: Đà Nẵng (Hưởng lợi từ yếu tố du lịch biển, thời tiết, mùa du lịch bắt đầu từ tháng 5 đến tháng hết 9).
                    + Ngày bắt đầu dự đoán: {ngayDuDoanRequest.Ngay_Bat_Dau_Du_doan.ToString("dd/MM/yyyy")}
                    + Ngày kết thúc dự đoán: {ngayDuDoanRequest.Ngay_Ket_Thuc_Du_doan.ToString("dd/MM/yyyy")}
                    + Loại phòng: {dataAIprice.Loai_Phong}
                    + Sức chứa: {dataAIprice.So_Nguoi_Lon} người lớn, {dataAIprice.So_Tre_Em} trẻ em
                    + Giá gốc (hiện tại): {dataAIprice.Gia_Goc} VND
                    + Tỉ lệ lấp đầy 7 ngày qua: {dataAIprice.OccupancyRateLast7Days} %
                    + Lịch sử giá đã duyệt gần đây (nếu có): {CheckGia}
                    

                    [DANH SÁCH SỰ KIỆN/NGÀY LỄ CẦN ĐỐI CHIẾU]
                    (Chỉ xét nếu thời gian dự đoán trùng hoặc sát trước 1-3 ngày)
                    - Tết Dương lịch: 01/01
                    - Tết Nguyên Đán: 15/01 - 30/02 (Âm lịch/khoảng thời gian tương đối)
                    - Giải phóng Miền Nam & Quốc tế Lao động: 30/04 - 01/05
                    - Quốc khánh: 02/09
                    - Noel: 23/12 - 25/12
                    - Lưu ý thêm: Các ngày Thứ 6, Thứ 7, Chủ Nhật được tính là cuối tuần.";
            
            var message = new AIMessageRequest
            {
                Message = new List<AIMessage>
                {
                    new AIMessage
                    {
                        Role = "system",
                        Content = "CHỈ trả về JSON thô, hợp lệ. Không sử dụng định dạng Markdown. Không bọc kết quả trong khối mã ```json"
                    },
                    new AIMessage
                    {
                        Role = "user",
                        Content = userPrompt
                    },
                },
                MaxTokens = 2048,
                Temperature = 0.7,
                TopP = 0.9,
            };
            var content = JsonSerializer.Serialize(message);
            HttpContent httpContent = new StringContent(content, Encoding.UTF8, "application/json");
            using HttpResponseMessage response = await _httpClient.PostAsync(endpoint, httpContent);
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var AIData = JsonSerializer.Deserialize<AIResponse>(responseContent);
                return AIData.Result.Response.ToString();
            }
            var errorr = await response.Content.ReadAsStringAsync();
            return null;
        }
        public async Task<CommonResponse> CreatePriceRoomAI(int idRoom, NgayDuDoanRequest ngayDuDoanRequest)
        {
            var result = await _unitOfWork.AIPriceRepository.GetDataAIPrice(idRoom);
            var Check = await _unitOfWork.BookingRepository.GetOccupancyRateLast7Days();
            if(result.PriceList != null)
            {
                var price = result.PriceList.Select(x => x.ToString());
                var day = result.DateList.Select(x => x.ToString());
            }
            var dataAIprice = new DataAIprice()
            {
                Gia_Goc =result.Gia_Goc,
                Loai_Phong =result.Loai_Phong,
                DateList = result.DateList == null ? null: result.DateList,
                PriceList = result.PriceList == null? null : result.PriceList,
                So_Nguoi_Lon = result.So_Nguoi_Lon,
                So_Tre_Em = result.So_Tre_Em,
                OccupancyRateLast7Days = Math.Round((Check.Tong_dat_phong / Check.Tong_phong)*100,2),
            };

            var dataAI = await GetMessageAIResponse(ngayDuDoanRequest, dataAIprice);
            if(dataAI == null)
            {
                return new CommonResponse
                {
                    StatusCode = 500,
                    Message = "lỗi kết nối AI"
                };
            }
            var priceAi = JsonSerializer.Deserialize<GiaAIResponse>(dataAI);
            _unitOfWork.BeginTransaction();
            try
            {
                await _unitOfWork.AIPriceRepository.CreateAIPricePrediction(idRoom, ngayDuDoanRequest, priceAi, _model);
                _unitOfWork.Commit();
                return new CommonResponse
                {
                    StatusCode = 201,
                    Message = $"Giá phòng đã được dự đoán"
                };

            }
            catch
            {
                _unitOfWork.Rollback();
                return new CommonResponse
                {
                    StatusCode = 400,
                    Message = $"Lỗi thêm vào giá dự đoán AI"
                };
            }
            finally
            {
                _unitOfWork.Dispose();
            }

        }
        public async Task<List<DSGiaApDungResponse>> GetGiaApDung()
        {
            var result = await _unitOfWork.AIPriceRepository.GetGiaApDung();
            return result;
        }

        public async Task<List<DSGiaDuDoanResponse>> GetListGiaDuDoan()
        {
            var result = await _unitOfWork.AIPriceRepository.GetListGiaDuDoan();
            return result;
        }
        public async Task<CommonResponse> CreateGiaAPDung(int idRoom, CreateGiaApDungRequest createGiaApDungRequest)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                await _unitOfWork.AIPriceRepository.CreateGiaAPDung(idRoom, createGiaApDungRequest);
                _unitOfWork.Commit();
                return new CommonResponse
                {
                    StatusCode = 201,
                    Message = $"Cập nhật giá áp dụng thành công"
                };
            }
            catch
            {
                _unitOfWork.Rollback();
                return new CommonResponse
                {
                    StatusCode = 400,
                    Message = $"Cập nhật giá áp dụng thất bại"
                };
            }
            finally
            {
                _unitOfWork.Dispose();
            }
        }

        public async Task<CommonResponse> DeleteGiaAPDungAndDuDoan(int idDuDoanGia)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                await _unitOfWork.AIPriceRepository.DeleteGiaAPDungAndDuDoan(idDuDoanGia);
                _unitOfWork.Commit();
                return new CommonResponse
                {
                    StatusCode = 200,
                    Message = $"Xóa thành công"
                };
            }
            catch
            {
                _unitOfWork.Rollback();
                return new CommonResponse
                {
                    StatusCode = 400,
                    Message = $"Cập nhật giá áp dụng thất bại"
                };
            }
            finally
            {
                _unitOfWork.Dispose();
            }
        }
    }
}
