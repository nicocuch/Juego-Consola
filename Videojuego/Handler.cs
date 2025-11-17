using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Videojuego
{
    public abstract class Handler
    {
        protected Handler next;

        public Handler SetNext(Handler handler)
        {
            next = handler;
            return handler;
        }

        public abstract void Handle(Request req);
    }
}
