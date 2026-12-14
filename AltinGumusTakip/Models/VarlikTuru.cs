using System;
using System.Collections.Generic;
using System.Text;

namespace AltinGumusTakip.Models;

/// <summary>
/// Takip edilen varlık türleri. İleride döviz eklemek için buraya yeni değer
/// (örn. Dolar = 3) ve VarlikKatalogu'na bir tanım eklemeniz yeterlidir.
/// </summary>
public enum VarlikTuru
{
    GramAltin = 1,
    GramGumus = 2
}