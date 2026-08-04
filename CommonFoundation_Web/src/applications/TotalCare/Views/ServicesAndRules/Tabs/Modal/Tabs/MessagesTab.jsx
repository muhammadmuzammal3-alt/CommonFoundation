import React, { useEffect } from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import { Container, Row, Col } from "reactstrap";
import { allSharedComponents } from "../../../../../../../shared";
import { servicesAndRulesActions } from "../../../../../Redux/Actions";
import { AvForm, AvRadioGroup, AvRadio } from "availity-reactstrap-validation";

//You can extract any shared component needed from here.
const { MultiSelectTabComponent } = allSharedComponents;

const CALCULATE_MESSAGE = {
  IN_COMBINATION: 1,
  INDIVIDUAL: 2,
};

const MessagesTab = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const gridConfiguration = {
    actionColumn: true,
    edit: false,
    delete: true,
    view: false,
    checkboxColumn: false,
  };

  const multiSelectGridConfiguration = {
    actionColumn: false,
    edit: false,
    delete: false,
    view: false,
    checkboxColumn: true,
    filter: true,
  };

  const tableHeaders = [
    {
      id: "globalCode",
      Header: "global_messages_code",
      accessor: "globalCode",
    },
    {
      id: "description",
      Header: "global_messages_description",
      accessor: "description",
      filter: "configurationalData",
      Cell: ({ value }) => (value ? t(value) : ""),
    },
    {
      id: "source.name",
      Header: "global_messages_message_type",
      accessor: "source.name",
    },
  ];

  const elementPrivilegesKeys = {
    btnAdd: "btn_add_global_messages",
    btnDelete: "btn_delete_global_messages",
    grid: "grid_global_Messages",
  };

  const handleChange = (e) => {
    e.persist();
    props.setMessageRelation(parseInt(e.target.value - 1));
  };

  const globalMessagesHandler = (data) => {
    let object = props.formState;
    object.globalMessages = [...data];
    props.setFormState({ ...object });
  };

  useEffect(() => {
    if (props.formModel.messageRelation) {
      props.setMessageRelation(parseInt(props.formModel.messageRelation));
    }
    // eslint-disable-next-line
  }, [props.formModel]);

  return (
    <>
      <Container>
        <Row>
          <Col>
            <AvForm className="form">
              <span className="form__form-group-label">
                {t("calculate_messages")}
              </span>
              <div className="form__form-group-input-wrap">
                <AvRadioGroup
                  inline
                  name="calculateMessages"
                  value={
                    props.formModel.messageRelation != null
                      ? props.formModel.messageRelation + 1
                      : null
                  }
                  onChange={handleChange}
                >
                  <AvRadio
                    className="radio-button"
                    label={t("in_combination")}
                    value={CALCULATE_MESSAGE.IN_COMBINATION}
                    disabled={props.formModel.disabled}
                  />
                  <AvRadio
                    className="radio-button"
                    label={t("individual")}
                    value={CALCULATE_MESSAGE.INDIVIDUAL}
                    disabled={props.formModel.disabled}
                  />
                </AvRadioGroup>
              </div>
            </AvForm>
          </Col>
        </Row>
      </Container>
      <MultiSelectTabComponent
        tableHeaders={[...tableHeaders]}
        gridConfiguration={gridConfiguration}
        multiSelectGridConfiguration={multiSelectGridConfiguration}
        headerTitle="global_messages"
        elementPrivilegesKeys={elementPrivilegesKeys}
        toastMessage="please_select_global_message"
        gridData={
          props.formState.globalMessages ? props.formState.globalMessages : []
        }
        gridAllData={props.allGlobalMessages}
        setGridData={globalMessagesHandler}
        isDisabled={props.formModel.disabled}
      />
    </>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  allGlobalMessages: state.globalMessages.allGlobalMessages,
  formState: state.servicesAndRules.formState,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setFormState: (data) => dispatch(servicesAndRulesActions.setFormState(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(MessagesTab);
