using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.Entities;

namespace WpfApp1.Services
{
    /// <summary>
    /// 柜子信息服务接口
    /// 定义对柜子信息进行CRUD（创建、读取、更新、删除）操作的服务契约
    /// 该接口用于抽象数据访问层，支持依赖注入和单元测试
    /// </summary>
    public interface ICabinetInfoService
    {
        /// <summary>
        /// 查询所有柜子信息
        /// </summary>
        /// <returns>返回所有柜子信息的列表，如果没有任何柜子则返回空列表</returns>
        /// <remarks>
        /// 典型使用场景：
        /// 1. 主界面显示所有柜子状态
        /// 2. 报表生成需要所有柜子数据
        /// 3. 批量操作前的数据准备
        /// </remarks>
        List<CabinetInfoModel> FindAllCabinetInfos();

        /// <summary>
        /// 根据柜子编号查询单个柜子信息
        /// </summary>
        /// <param name="id">柜子的唯一标识符（柜子编号）</param>
        /// <returns>
        /// 如果找到对应柜子则返回 CabinetInfoModel 对象
        /// 如果未找到则返回 null
        /// </returns>
        /// <remarks>
        /// 典型使用场景：
        /// 1. 查看特定柜子详情
        /// 2. 编辑或删除特定柜子前的验证
        /// 3. 根据柜子编号进行特定操作
        /// </remarks>
        CabinetInfoModel? FindCabinetInfoByCabinetCode(int id);

        /// <summary>
        /// 编辑单个柜子信息
        /// </summary>
        /// <param name="para">包含更新后信息的柜子模型对象</param>
        /// <returns>受影响的行数，通常为 1（成功）或 0（失败）</returns>
        /// <remarks>
        /// 典型使用场景：
        /// 1. 修改柜子状态（如回温状态）
        /// 2. 更新柜子配置参数
        /// 3. 修正柜子信息错误
        /// </remarks>
        int EditCabinetInfo(CabinetInfoModel para);

        /// <summary>
        /// 添加新的柜子信息
        /// </summary>
        /// <param name="info">包含新柜子信息的模型对象</param>
        /// <returns>受影响的行数，通常为 1（成功）或 0（失败）</returns>
        /// <remarks>
        /// 典型使用场景：
        /// 1. 系统初始化时添加柜子
        /// 2. 扩展系统时新增柜子
        /// 3. 备份恢复后重建柜子信息
        /// </remarks>
        int AddCabinetInfo(CabinetInfoModel info);

        /// <summary>
        /// 异步批量编辑柜子信息列表
        /// </summary>
        /// <param name="infoList">需要更新的柜子信息集合</param>
        /// <returns>
        /// 返回受影响的行数任务
        /// 成功时返回更新的柜子数量，失败时可能抛出异常
        /// </returns>
        /// <remarks>
        /// 典型使用场景：
        /// 1. 批量更新柜子状态（如批量完成回温）
        /// 2. 定时任务批量处理
        /// 3. 系统启动时的批量初始化
        /// 
        /// 注意：这是接口中唯一的异步方法，适用于性能敏感或需要并发的场景
        /// </remarks>
        Task<int> EditCabinetInfoList(IEnumerable<CabinetInfoModel> infoList);
    }
}