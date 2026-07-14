using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryLending.Domain.Events;
// A record of something that already happened - immutable, no behavior.
// Named in the past tense ("CheckedOut", not "CheckOut") because that's the DDD convention for domain events.

public sealed record BookCheckedOutEvent(Guid BookId, DateTime OccuredAtUtc);
