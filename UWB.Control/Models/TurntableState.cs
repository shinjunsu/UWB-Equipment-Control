using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UWB.Control.Models
{
    public enum TurntableState
    {
      Idle,             // 턴테이블 회전 대기 상태 (원점 상태)
      WaitCondition,    // 턴테이블 회전 조건 허가 대기 상태
      Rotationg,        // 턴테이블 회전 중
      Error             // 에러발생

    }
}
