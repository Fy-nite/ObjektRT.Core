namespace ObjektRT.Core.Builder;

using System;
using System.Collections.Generic;
using ObjektRT.Core.AST;
using OpCode = ObjektRT.Core.AST.OpCode;

/// <summary>
/// Fluent API for building IR modules using AST nodes
/// </summary>
public sealed class IRBuilder
{
    private ModuleNode _module;

    public IRBuilder(string moduleName)
    {
        _module = new ModuleNode(moduleName);
    }

    public ModuleNode Build() => _module;

    // ========================================================================
    // Type Building
    // ========================================================================

    public ClassBuilder Class(string name)
    {
        var classNode = new ClassNode(name);
        _module.Classes.Add(classNode);
        return new ClassBuilder(this, classNode);
    }

    public InterfaceBuilder Interface(string name)
    {
        var interfaceNode = new InterfaceNode(name);
        _module.Interfaces.Add(interfaceNode);
        return new InterfaceBuilder(this, interfaceNode);
    }

    public StructBuilder Struct(string name)
    {
        var structNode = new StructNode(name);
        _module.Structs.Add(structNode);
        return new StructBuilder(this, structNode);
    }
}

/// <summary>
/// Builder for class definitions
/// </summary>
public sealed class ClassBuilder
{
    private readonly IRBuilder _builder;
    private readonly ClassNode _class;

    internal ClassBuilder(IRBuilder builder, ClassNode classNode)
    {
        _builder = builder;
        _class = classNode;
    }

    public ClassBuilder Access(AccessModifier access)
    {
        _class.Modifiers.Add(access);
        return this;
    }

    public ClassBuilder Namespace(string ns)
    {
        _class.Namespace = ns;
        return this;
    }

    public ClassBuilder Extends(string baseType)
    {
        _class.BaseType = baseType;
        return this;
    }

    public ClassBuilder Implements(params string[] interfaces)
    {
        _class.Interfaces.AddRange(interfaces);
        return this;
    }

    public ClassBuilder Abstract()
    {
        _class.IsAbstract = true;
        return this;
    }

    public ClassBuilder Sealed()
    {
        _class.IsSealed = true;
        return this;
    }

    /// <summary>Attaches an annotation (e.g. <c>@DllImport("x.dll")</c>) to the class.</summary>
    public ClassBuilder Attribute(string name, params string[] arguments)
    {
        _class.Attributes.Add(new AttributeNode(name, arguments));
        return this;
    }

    /// <summary>Attaches an annotation with named arguments to the class.</summary>
    public ClassBuilder Attribute(string name, string[] positionalArgs, Dictionary<string, string>? namedArgs)
    {
        var attr = new AttributeNode(name, positionalArgs);
        if (namedArgs != null)
            foreach (var kv in namedArgs)
                attr.NamedArguments[kv.Key] = kv.Value;
        _class.Attributes.Add(attr);
        return this;
    }

    public ClassBuilder Generic(params string[] parameters)
    {
        foreach (var param in parameters)
        {
            _class.GenericParameters.Add(new GenericParameterNode(param));
        }
        return this;
    }

    public FieldBuilder Field(string name, TypeRef type)
    {
        var field = new FieldNode(name, type);
        _class.Fields.Add(field);
        return new FieldBuilder(this, field);
    }

    public MethodBuilder Method(string name, TypeRef returnType)
    {
        var method = new MethodNode(name) { ReturnType = returnType };
        _class.Methods.Add(method);
        return new MethodBuilder(this, method);
    }

    public MethodBuilder Constructor()
    {
        var ctor = new ConstructorNode();
        _class.Constructors.Add(ctor);
        return new MethodBuilder(this, ctor);
    }

    public IRBuilder EndClass()
    {
        return _builder;
    }
}

/// <summary>
/// Builder for interface definitions
/// </summary>
public sealed class InterfaceBuilder
{
    private readonly IRBuilder _builder;
    private readonly InterfaceNode _interface;

    internal InterfaceBuilder(IRBuilder builder, InterfaceNode interfaceNode)
    {
        _builder = builder;
        _interface = interfaceNode;
    }

    public InterfaceBuilder Access(AccessModifier access)
    {
        _interface.Access = access;
        return this;
    }

    public InterfaceBuilder Namespace(string ns)
    {
        _interface.Namespace = ns;
        return this;
    }

    public InterfaceBuilder Method(string name, TypeRef returnType)
    {
        _interface.Methods.Add(new MethodSignature(name) { ReturnType = returnType });
        return this;
    }

    public IRBuilder EndInterface() => _builder;
}

/// <summary>
/// Builder for struct definitions
/// </summary>
public sealed class StructBuilder
{
    private readonly IRBuilder _builder;
    private readonly StructNode _struct;

    internal StructBuilder(IRBuilder builder, StructNode structNode)
    {
        _builder = builder;
        _struct = structNode;
    }

    public StructBuilder Access(AccessModifier access)
    {
        _struct.Access = access;
        return this;
    }

    public StructBuilder Field(string name, TypeRef type)
    {
        _struct.Fields.Add(new FieldNode(name, type));
        return this;
    }

    /// <summary>Attaches an annotation to the struct.</summary>
    public StructBuilder Attribute(string name, params string[] arguments)
    {
        _struct.Attributes.Add(new AttributeNode(name, arguments));
        return this;
    }

    /// <summary>Attaches an annotation with named arguments to the struct.</summary>
    public StructBuilder Attribute(string name, string[] positionalArgs, Dictionary<string, string>? namedArgs)
    {
        var attr = new AttributeNode(name, positionalArgs);
        if (namedArgs != null)
            foreach (var kv in namedArgs)
                attr.NamedArguments[kv.Key] = kv.Value;
        _struct.Attributes.Add(attr);
        return this;
    }

    public IRBuilder EndStruct() => _builder;
}

/// <summary>
/// Builder for field definitions
/// </summary>
public sealed class FieldBuilder
{
    private readonly ClassBuilder _classBuilder;
    private readonly FieldNode _field;

    internal FieldBuilder(ClassBuilder classBuilder, FieldNode field)
    {
        _classBuilder = classBuilder;
        _field = field;
    }

    public FieldBuilder Access(AccessModifier access)
    {
        _field.Access = access;
        return this;
    }

    public FieldBuilder Static()
    {
        _field.IsStatic = true;
        return this;
    }

    public FieldBuilder ReadOnly()
    {
        _field.IsReadOnly = true;
        return this;
    }

    public FieldBuilder InitialValue(object value)
    {
        _field.InitialValue = value;
        return this;
    }

    public ClassBuilder EndField() => _classBuilder;
}

/// <summary>
/// Builder for method definitions
/// </summary>
public sealed class MethodBuilder
{
    private readonly ClassBuilder? _classBuilder;
    private readonly MethodNode? _method;
    private readonly ConstructorNode? _ctor;

    internal MethodBuilder(ClassBuilder classBuilder, MethodNode method)
    {
        _classBuilder = classBuilder;
        _method = method;
    }

    internal MethodBuilder(ClassBuilder classBuilder, ConstructorNode ctor)
    {
        _classBuilder = classBuilder;
        _ctor = ctor;
    }

    public MethodBuilder Access(AccessModifier access)
    {
        if (_method != null) _method.Access = access;
        return this;
    }

    public MethodBuilder Static()
    {
        if (_method != null) _method.IsStatic = true;
        return this;
    }

    public MethodBuilder Virtual()
    {
        if (_method != null) _method.IsVirtual = true;
        return this;
    }

    /// <summary>Attaches an annotation to the method (or constructor).</summary>
    public MethodBuilder Attribute(string name, params string[] arguments)
    {
        var attr = new AttributeNode(name, arguments);
        if (_method != null) _method.Attributes.Add(attr);
        else if (_ctor != null) _ctor.Attributes.Add(attr);
        return this;
    }

    /// <summary>Attaches an annotation with named arguments to the method (or constructor).</summary>
    public MethodBuilder Attribute(string name, string[] positionalArgs, Dictionary<string, string>? namedArgs)
    {
        var attr = new AttributeNode(name, positionalArgs);
        if (namedArgs != null)
            foreach (var kv in namedArgs)
                attr.NamedArguments[kv.Key] = kv.Value;
        if (_method != null) _method.Attributes.Add(attr);
        else if (_ctor != null) _ctor.Attributes.Add(attr);
        return this;
    }

    public MethodBuilder Override()
    {
        if (_method != null) _method.IsOverride = true;
        return this;
    }

    public MethodBuilder Abstract()
    {
        if (_method != null) _method.IsAbstract = true;
        return this;
    }

    public MethodBuilder Parameter(string name, TypeRef type)
    {
        var param = new ParameterNode(name, type);
        if (_method != null) _method.Parameters.Add(param);
        else if (_ctor != null) _ctor.Parameters.Add(param);
        return this;
    }

    public MethodBuilder Local(string name, TypeRef type)
    {
        var local = new LocalDeclarationStatement(name, type);
        if (_method != null) _method.Locals.Add(local);
        else if (_ctor != null) _ctor.Locals.Add(local);
        return this;
    }

    public InstructionBuilder Body()
    {
        var body = _method?.Body ?? _ctor?.Body ?? new BlockStatement(new());
        if (_method != null) _method.Body = body;
        else if (_ctor != null) _ctor.Body = body;
        return new InstructionBuilder(this, body.Statements);
    }

    public ClassBuilder? EndMethod()
    {
        return _classBuilder;
    }
}

/// <summary>
/// Builder for emitting instructions into an AST BlockStatement
/// </summary>
public sealed class InstructionBuilder
{
    private readonly MethodBuilder _methodBuilder;
    private readonly List<Statement> _statements;

    internal InstructionBuilder(MethodBuilder methodBuilder, List<Statement> statements)
    {
        _methodBuilder = methodBuilder;
        _statements = statements;
    }

    internal SourceLocation? _currentLocation;

    public InstructionBuilder SetLocation(int line, int column, string? sourceLine = null, string? sourceFile = null)
    {
        _currentLocation = new SourceLocation(line, column, sourceLine, sourceFile);
        return this;
    }

    public InstructionBuilder ClearLocation()
    {
        _currentLocation = null;
        return this;
    }

    private InstructionBuilder Emit(OpCode opCode, string? operand = null)
    {
        var instruction = new SimpleInstruction(opCode, operand) { Location = _currentLocation };
        _statements.Add(new InstructionStatement(instruction) { Location = _currentLocation });
        return this;
    }

    // Load/Store
    public InstructionBuilder Ldarg(int index) => Emit(OpCode.Ldarg, index.ToString());
    public InstructionBuilder Starg(int index) => Emit(OpCode.Starg, index.ToString());
    public InstructionBuilder Ldloc(string name) => Emit(OpCode.Ldloc, name);
    public InstructionBuilder Stloc(string name) => Emit(OpCode.Stloc, name);
    
    public InstructionBuilder Local(string name, TypeRef type)
    {
        _methodBuilder.Local(name, type);
        return this;
    }
    
    public InstructionBuilder Ldfld(FieldReference field)
    {
        var instr = new SimpleInstruction(OpCode.Ldfld, $"{field.DeclaringType.Name}::{field.Name}") { Location = _currentLocation };
        _statements.Add(new InstructionStatement(instr) { Location = _currentLocation });
        return this;
    }

    public InstructionBuilder Ldsfld(FieldReference field)
    {
        var instr = new SimpleInstruction(OpCode.Ldsfld, $"{field.DeclaringType.Name}::{field.Name}") { Location = _currentLocation };
        _statements.Add(new InstructionStatement(instr) { Location = _currentLocation });
        return this;
    }

    public InstructionBuilder Stsfld(FieldReference field)
    {
        var instr = new SimpleInstruction(OpCode.Stsfld, $"{field.DeclaringType.Name}::{field.Name}") { Location = _currentLocation };
        _statements.Add(new InstructionStatement(instr) { Location = _currentLocation });
        return this;
    }

    public InstructionBuilder LdcI4(int value) => Emit(OpCode.LdcI4, value.ToString());
    public InstructionBuilder LdcI8(long value) => Emit(OpCode.LdcI8, value.ToString(System.Globalization.CultureInfo.InvariantCulture));
    public InstructionBuilder LdcR4(float value) => Emit(OpCode.LdcR4, value.ToString(System.Globalization.CultureInfo.InvariantCulture));
    public InstructionBuilder LdcR8(double value) => Emit(OpCode.LdcR8, value.ToString(System.Globalization.CultureInfo.InvariantCulture));
    public InstructionBuilder Ldstr(string value) => Emit(OpCode.Ldstr, value);
    public InstructionBuilder Ldnull() => Emit(OpCode.Ldnull);

    public InstructionBuilder Stfld(FieldReference field)
    {
        var instr = new SimpleInstruction(OpCode.Stfld, $"{field.DeclaringType.Name}::{field.Name}") { Location = _currentLocation };
        _statements.Add(new InstructionStatement(instr) { Location = _currentLocation });
        return this;
    }

    // Arithmetic
    public InstructionBuilder Add() => Emit(OpCode.Add);
    public InstructionBuilder Sub() => Emit(OpCode.Sub);
    public InstructionBuilder Mul() => Emit(OpCode.Mul);
    public InstructionBuilder Div() => Emit(OpCode.Div);
    public InstructionBuilder Rem() => Emit(OpCode.Rem);
    public InstructionBuilder Neg() => Emit(OpCode.Neg);

    // Logical
    public InstructionBuilder And() => Emit(OpCode.And);
    public InstructionBuilder Or() => Emit(OpCode.Or);
    public InstructionBuilder Xor() => Emit(OpCode.Xor);
    public InstructionBuilder Not() => Emit(OpCode.Not);

    // Bit shift
    public InstructionBuilder Shl() => Emit(OpCode.Shl);

    // Comparison
    public InstructionBuilder Ceq() => Emit(OpCode.Ceq);
    public InstructionBuilder Cgt() => Emit(OpCode.Cgt);
    public InstructionBuilder Clt() => Emit(OpCode.Clt);
    
    public InstructionBuilder Cne() => Ceq().Not();
    public InstructionBuilder Cge() => Clt().Not();
    public InstructionBuilder Cle() => Cgt().Not();

    // Calls
    public InstructionBuilder Call(MethodReference method) 
    {
        var instr = new CallInstruction(method, new List<TypeRef>(), false) { Location = _currentLocation };
        _statements.Add(new InstructionStatement(instr) { Location = _currentLocation });
        return this;
    }

    public InstructionBuilder Callvirt(MethodReference method)
    {
        var instr = new CallInstruction(method, new List<TypeRef>(), true) { Location = _currentLocation };
        _statements.Add(new InstructionStatement(instr) { Location = _currentLocation });
        return this;
    }

    public InstructionBuilder Callnative(MethodReference method)
    {
        var instr = new CallInstruction(method, new List<TypeRef>(), false, true) { Location = _currentLocation };
        _statements.Add(new InstructionStatement(instr) { Location = _currentLocation });
        return this;
    }

    // Object operations
    public InstructionBuilder Ldelem() => Emit(OpCode.Ldelem);
    public InstructionBuilder Stelem() => Emit(OpCode.Stelem);
    public InstructionBuilder Ldlen() => Emit(OpCode.Ldlen);

    // ── Pointer operations ─────────────────────────────────────────
    public InstructionBuilder Ldptr() => Emit(OpCode.Ldptr);
    public InstructionBuilder LdptrI8() => Emit(OpCode.LdptrI8);
    public InstructionBuilder LdptrR4() => Emit(OpCode.LdptrR4);
    public InstructionBuilder LdptrR8() => Emit(OpCode.LdptrR8);
    public InstructionBuilder StptrI4() => Emit(OpCode.StptrI4);
    public InstructionBuilder StptrI8() => Emit(OpCode.StptrI8);
    public InstructionBuilder StptrR4() => Emit(OpCode.StptrR4);
    public InstructionBuilder StptrR8() => Emit(OpCode.StptrR8);
    public InstructionBuilder PtrAddr() => Emit(OpCode.PtrAddr);
    public InstructionBuilder PtrLen() => Emit(OpCode.PtrLen);
    public InstructionBuilder PtrAlloc() => Emit(OpCode.PtrAlloc);
    public InstructionBuilder PtrFree() => Emit(OpCode.PtrFree);

    /// <summary>Emits a raw single opcode with an optional raw operand. Used by
    /// the inline <c>IL { ... }</c> block so users can call any instruction.</summary>
    public InstructionBuilder EmitRaw(OpCode opCode, string? operand = null) => Emit(opCode, operand);

    public InstructionBuilder Newarr(TypeRef elementType)
    {
        var instr = new SimpleInstruction(OpCode.Newarr, elementType.Name) { Location = _currentLocation };
        _statements.Add(new InstructionStatement(instr) { Location = _currentLocation });
        return this;
    }

    public InstructionBuilder Newobj(TypeRef type, MethodReference? constructor = null)
    {
        var instr = new NewObjInstruction(type, constructor, new List<TypeRef>()) { Location = _currentLocation };
        _statements.Add(new InstructionStatement(instr) { Location = _currentLocation });
        return this;
    }

    // Stack
    public InstructionBuilder Dup() => Emit(OpCode.Dup);
    public InstructionBuilder Pop() => Emit(OpCode.Pop);
    
    public InstructionBuilder Isinst(string typeName) => Emit(OpCode.Isinst, typeName);

    // Control flow
    public InstructionBuilder Ret() => Emit(OpCode.Ret);
    public InstructionBuilder Break() => Emit(OpCode.Break);
    public InstructionBuilder Continue() => Emit(OpCode.Continue);

    public InstructionBuilder If(string condition, Action<InstructionBuilder> thenBlock, Action<InstructionBuilder>? elseBlock = null)
    {
        var thenStatements = new List<Statement>();
        var thenBuilder = new InstructionBuilder(_methodBuilder, thenStatements) { _currentLocation = _currentLocation };
        thenBlock(thenBuilder);
        
        BlockStatement? elseStmt = null;
        if (elseBlock != null)
        {
            var elseStatements = new List<Statement>();
            var elseBuilder = new InstructionBuilder(_methodBuilder, elseStatements) { _currentLocation = _currentLocation };
            elseBlock(elseBuilder);
            elseStmt = new BlockStatement(elseStatements) { Location = _currentLocation };
        }

        var ifStmt = new IfStatement(condition, new BlockStatement(thenStatements) { Location = _currentLocation }, elseStmt) { Location = _currentLocation };
        _statements.Add(ifStmt);
        return this;
    }

    public InstructionBuilder While(string condition, Action<InstructionBuilder> body)
    {
        var bodyStatements = new List<Statement>();
        var bodyBuilder = new InstructionBuilder(_methodBuilder, bodyStatements) { _currentLocation = _currentLocation };
        body(bodyBuilder);
        var whileStmt = new WhileStatement(condition, new BlockStatement(bodyStatements) { Location = _currentLocation }) { Location = _currentLocation };
        _statements.Add(whileStmt);
        return this;
    }

    public InstructionBuilder Switch(string expression, Action<SwitchBuilder> cases)
    {
        var switchBuilder = new SwitchBuilder(_methodBuilder, _currentLocation);
        cases(switchBuilder);
        var switchStmt = new SwitchStatement(expression, switchBuilder.Cases) { Location = _currentLocation };
        _statements.Add(switchStmt);
        return this;
    }

    public MethodBuilder EndBody() => _methodBuilder;

    public InstructionBuilder Try(Action<InstructionBuilder> tryBody, Action<TryBuilder>? catchBuilder = null, Action<InstructionBuilder>? finallyBody = null)
    {
        var tryStatements = new List<Statement>();
        var tryB = new InstructionBuilder(_methodBuilder, tryStatements) { _currentLocation = _currentLocation };
        tryBody(tryB);
        var tryBlock = new BlockStatement(tryStatements) { Location = _currentLocation };

        var catches = new List<CatchClause>();
        BlockStatement? finallyBlock = null;

        if (catchBuilder != null)
        {
            var tb = new TryBuilder(_methodBuilder, _currentLocation);
            catchBuilder(tb);
            catches.AddRange(tb.Clauses);
        }

        if (finallyBody != null)
        {
            var finStatements = new List<Statement>();
            var finB = new InstructionBuilder(_methodBuilder, finStatements) { _currentLocation = _currentLocation };
            finallyBody(finB);
            finallyBlock = new BlockStatement(finStatements) { Location = _currentLocation };
        }

        var tryStmt = new TryStatement(tryBlock, catches, finallyBlock) { Location = _currentLocation };
        _statements.Add(tryStmt);
        return this;
    }

    public InstructionBuilder Throw(Statement? value = null)
    {
        var throwStmt = new ThrowStatement(value) { Location = _currentLocation };
        _statements.Add(throwStmt);
        return this;
    }
}

public sealed class TryBuilder
{
    private readonly MethodBuilder _methodBuilder;
    private readonly SourceLocation? _location;
    public List<CatchClause> Clauses { get; } = new();

    internal TryBuilder(MethodBuilder methodBuilder, SourceLocation? location)
    {
        _methodBuilder = methodBuilder;
        _location = location;
    }

    public TryBuilder Catch(string? exceptionType, string exceptionVar, Action<InstructionBuilder> body)
    {
        var bodyStatements = new List<Statement>();
        var bodyBuilder = new InstructionBuilder(_methodBuilder, bodyStatements) { _currentLocation = _location };
        body(bodyBuilder);
        Clauses.Add(new CatchClause(exceptionType, exceptionVar, new BlockStatement(bodyStatements) { Location = _location }) { Location = _location });
        return this;
    }
}

public sealed class SwitchBuilder
{
    private readonly MethodBuilder _methodBuilder;
    private readonly SourceLocation? _location;
    public List<SwitchCase> Cases { get; } = new();

    internal SwitchBuilder(MethodBuilder methodBuilder, SourceLocation? location)
    {
        _methodBuilder = methodBuilder;
        _location = location;
    }

    public SwitchBuilder Case(int? value, Action<InstructionBuilder> body)
    {
        var bodyStatements = new List<Statement>();
        var bodyBuilder = new InstructionBuilder(_methodBuilder, bodyStatements) { _currentLocation = _location };
        body(bodyBuilder);
        Cases.Add(new SwitchCase(value, new BlockStatement(bodyStatements) { Location = _location }) { Location = _location });
        return this;
    }

    public SwitchBuilder Case(string value, Action<InstructionBuilder> body)
    {
        var bodyStatements = new List<Statement>();
        var bodyBuilder = new InstructionBuilder(_methodBuilder, bodyStatements) { _currentLocation = _location };
        body(bodyBuilder);
        Cases.Add(new SwitchCase(null, new BlockStatement(bodyStatements) { Location = _location }) { Location = _location, StringValue = value });
        return this;
    }
}
